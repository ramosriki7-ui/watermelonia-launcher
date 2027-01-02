"""Overnight local Qwen 3D block-model upgrade loop for Watermelonia ($0 cloud tokens).

Calls local Ollama `qwen3-coder:30b` on RX 7900 XTX to upgrade simple/flat block JSON models
(<=4 elements) into crisp multi-element 3D models (bevels, recessed cores, corner braces, lamps).
Strictly validates JSON, coordinates, UVs, and texture refs before overwriting any file.
Backs up every original to backup_dir and writes QWEN_MODEL_REPORT.md on completion.
"""
import json
import pathlib
import re
import shutil
import time
import urllib.request

ROOT = pathlib.Path(r"C:\Users\Gaap\Projects\minecraft-watermelonia")
ASSETS = ROOT / "custom-mod/watermelonia-suite/src/main/resources/assets"
BACKUP = ROOT / "scripts/model_backups"
LOG_FILE = ROOT / "scripts/qwen_model_loop.log"
REPORT_FILE = ROOT / "QWEN_MODEL_REPORT.md"

NAMESPACES = (
    "watermelonia_warfront",
    "watermelonia_defense",
    "watermelonia_aviation",
    "watermelonia_arsenal",
    "watermelonia",
)
VALID_FACES = {"north", "south", "east", "west", "up", "down"}
SAFE_VANILLA_TEX = {
    "dark": "minecraft:block/polished_deepslate",
    "metal": "minecraft:block/iron_block",
    "gold": "minecraft:block/gold_block",
    "copper": "minecraft:block/copper_block",
    "glow": "minecraft:block/sea_lantern",
    "accent": "minecraft:block/redstone_block",
}


def log(msg: str) -> None:
    line = f"[{time.strftime('%Y-%m-%d %H:%M:%S')}] {msg}"
    print(line, flush=True)
    LOG_FILE.parent.mkdir(parents=True, exist_ok=True)
    with LOG_FILE.open("a", encoding="utf-8") as f:
        f.write(line + "\n")


def validate_model(obj: dict) -> tuple[bool, str]:
    if not isinstance(obj, dict):
        return False, "not a dict"
    textures = obj.get("textures")
    elements = obj.get("elements")
    if not isinstance(textures, dict) or not textures:
        return False, "missing textures dict"
    if not isinstance(elements, list) or not (6 <= len(elements) <= 24):
        return False, f"element count {len(elements) if isinstance(elements, list) else 'bad'} not in 6..24"
    for i, el in enumerate(elements):
        if not isinstance(el, dict):
            return False, f"el {i} not dict"
        frm, to = el.get("from"), el.get("to")
        if not (isinstance(frm, list) and isinstance(to, list) and len(frm) == 3 and len(to) == 3):
            return False, f"el {i} bad from/to"
        for a in range(3):
            if not (isinstance(frm[a], (int, float)) and isinstance(to[a], (int, float))):
                return False, f"el {i} non-numeric coord"
            if frm[a] < 0 or to[a] > 16 or frm[a] >= to[a]:
                return False, f"el {i} out-of-bounds {frm}->{to}"
        faces = el.get("faces")
        if not isinstance(faces, dict) or not faces:
            return False, f"el {i} missing faces"
        for fname, fdata in faces.items():
            if fname not in VALID_FACES or not isinstance(fdata, dict):
                return False, f"el {i} bad face {fname}"
            tref = fdata.get("texture", "")
            if not (isinstance(tref, str) and tref.startswith("#") and tref[1:] in textures):
                return False, f"el {i} face {fname} unknown tex {tref}"
            uv = fdata.get("uv")
            if uv is not None:
                if not (isinstance(uv, list) and len(uv) == 4 and all(isinstance(v, (int, float)) and 0 <= v <= 16 for v in uv)):
                    return False, f"el {i} face {fname} bad uv {uv}"
    return True, "ok"


def ask_qwen(ns: str, name: str, old_json: dict) -> dict | None:
    tex_pool = dict(SAFE_VANILLA_TEX)
    for k, v in (old_json.get("textures") or {}).items():
        if isinstance(v, str) and ":" in v:
            tex_pool[k] = v
    particle = old_json.get("textures", {}).get("particle") or next(iter(tex_pool.values()))
    tex_pool["particle"] = particle

    prompt = (
        f"Upgrade Minecraft 1.21.1 block model `{ns}:{name}` into a crisp, detailed 3D multi-element JSON model.\n"
        f"Use ONLY these exact texture keys in `textures`: {json.dumps(tex_pool)}\n"
        "Requirements:\n"
        "- Output valid JSON ONLY inside ```json ... ```.\n"
        "- Include `\"parent\": \"minecraft:block/block\"`, `\"textures\"`, and `\"elements\"` with **8 to 14 elements**.\n"
        "- Design real 3D silhouette: stepped base plinth, corner braces/pillars, recessed inner core or chamber, "
        "horizontal trim band, top cap/collar, and small glowing indicator accents.\n"
        "- ALL `from` and `to` coords strictly in `[0, 16]` with `from[i] < to[i]`.\n"
        "- ALL `uv` values strictly in `[0, 16]` (4 numbers per face).\n"
        "- Every face texture MUST be `#key` from the `textures` dict above.\n"
        "- Zero comments, zero trailing commas."
    )
    body = json.dumps({
        "model": "qwen3-coder:30b",
        "stream": False,
        "keep_alive": "15m",
        "options": {"temperature": 0.35, "num_ctx": 6144},
        "messages": [
            {"role": "system", "content": "You are a precision Minecraft 3D Blockbench JSON modeler. Output ONLY valid JSON inside a single ```json ... ``` block."},
            {"role": "user", "content": prompt},
        ],
    }).encode("utf-8")
    req = urllib.request.Request(
        "http://127.0.0.1:11434/api/chat",
        data=body,
        headers={"Content-Type": "application/json"},
    )
    with urllib.request.urlopen(req, timeout=180) as resp:
        txt = json.loads(resp.read().decode("utf-8"))["message"]["content"]
    m = re.search(r"```json\s*(.*?)\s*```", txt, re.S)
    raw = (m.group(1) if m else txt).strip()
    return json.loads(raw)


def main():
    candidates = []
    for ns in NAMESPACES:
        mdir = ASSETS / ns / "models" / "block"
        if not mdir.exists():
            continue
        for p in sorted(mdir.glob("*.json")):
            try:
                d = json.loads(p.read_text(encoding="utf-8"))
            except Exception:
                continue
            els = d.get("elements", [])
            if len(els) <= 4:
                candidates.append((ns, p.stem, p, d))

    log(f"Starting Qwen 3D model loop on {len(candidates)} candidate block models.")
    upgraded, failed = [], []

    for ns, name, path, old_json in candidates:
        ok_saved = False
        last_reason = ""
        for attempt in range(1, 4):
            try:
                t0 = time.time()
                cand = ask_qwen(ns, name, old_json)
                valid, reason = validate_model(cand)
                if valid:
                    bak = BACKUP / ns / path.name
                    bak.parent.mkdir(parents=True, exist_ok=True)
                    if not bak.exists():
                        shutil.copy2(path, bak)
                    path.write_text(json.dumps(cand, indent=2) + "\n", encoding="utf-8")
                    el_n = len(cand["elements"])
                    log(f"UPGRADED {ns}:{name} -> {el_n} elements ({time.time()-t0:.1f}s, try {attempt})")
                    upgraded.append((ns, name, len(old_json.get("elements", [])), el_n))
                    ok_saved = True
                    break
                last_reason = reason
                log(f"RETRY {ns}:{name} try {attempt}: {reason}")
            except Exception as e:
                last_reason = str(e)[:120]
                log(f"ERROR {ns}:{name} try {attempt}: {last_reason}")
        if not ok_saved:
            failed.append((ns, name, last_reason))

    lines = [
        "# Qwen 3D Model Upgrade Report",
        "",
        f"Completed: {time.strftime('%Y-%m-%d %H:%M:%S')}",
        f"- Candidates found: **{len(candidates)}**",
        f"- Upgraded & validated: **{len(upgraded)}**",
        f"- Skipped (kept original safely): **{len(failed)}**",
        "",
        "## Upgraded Models",
        "| Mod | Block | Old Elements | New Elements |",
        "|---|---|---|---|",
    ]
    for ns, name, o, n in upgraded:
        lines.append(f"| `{ns}` | `{name}` | {o} | **{n}** |")
    if failed:
        lines += ["", "## Kept Original", "| Mod | Block | Reason |", "|---|---|---|"]
        for ns, name, r in failed:
            lines.append(f"| `{ns}` | `{name}` | {r} |")
    REPORT_FILE.write_text("\n".join(lines) + "\n", encoding="utf-8")
    log(f"LOOP COMPLETE: {len(upgraded)} upgraded, {len(failed)} kept original. Report -> {REPORT_FILE}")


if __name__ == "__main__":
    main()
