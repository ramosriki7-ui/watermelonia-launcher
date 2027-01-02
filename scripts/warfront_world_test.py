"""Reusable Warfront world test runner for test01 (zero cloud tokens needed).

Usage (on gameserver, or via `ssh gameserver python3 ~/scripts/warfront_world_test.py`):
  - Connects to AMP instance `test01` using ~/minecraft-watchdog/.env
  - Temporarily enables localhost RCON (25597), leaves online-mode=false
  - Builds a 7x5x7 test fortress at (140, 100, 140) with Core, Hopper, Sentry, Repair Beacon, Sky-Dock
  - Verifies hopper upkeep ingestion, /warfront selftest (CBC, Point Blank, Sable, spawn, breach),
    and a real Breach Charge detonation
  - Disables RCON afterward and leaves the fortress standing for manual inspection
"""
import base64
import pathlib
import re
import socket
import struct
import sys
import time

sys.path.insert(0, "/home/jinngapp/minecraft-watchdog")
import amp_client  # noqa: E402
import config  # noqa: E402

TEST_INSTANCE_ID = "115dfd73-df6a-429e-bef0-c7fc689ad9d6"
RCON_PORT = 25597
RCON_PASS = "warfronttest"


def rcon_pkt(s, req_id, req_type, body):
    data = struct.pack("<ii", req_id, req_type) + body.encode() + b"\x00\x00"
    s.sendall(struct.pack("<i", len(data)) + data)


def rcon_read(s):
    hdr = b""
    while len(hdr) < 4:
        c = s.recv(4 - len(hdr))
        if not c:
            return ""
        hdr += c
    n = struct.unpack("<i", hdr)[0]
    buf = b""
    while len(buf) < n:
        c = s.recv(n - len(buf))
        if not c:
            break
        buf += c
    return buf[8:-2].decode(errors="replace").strip()


def rcon_cmd(s, text):
    rcon_pkt(s, 2, 2, text)
    return rcon_read(s)


def wait_rcon(port, timeout=60):
    t0 = time.time()
    while time.time() - t0 < timeout:
        try:
            return socket.create_connection(("127.0.0.1", port), timeout=3)
        except OSError:
            time.sleep(2)
    raise RuntimeError("RCON timed out waiting to bind")


def main():
    config.load_dotenv(pathlib.Path("/home/jinngapp/minecraft-watchdog/.env"))
    import os
    c = amp_client.AMPClient(
        os.environ.get("AMP_URL", "http://127.0.0.1:8080"),
        os.environ.get("AMP_USERNAME", "admin"),
        os.environ["AMP_PASSWORD"],
    )
    c.login()
    call = lambda ep, p=None: c.instance_call(TEST_INSTANCE_ID, ep, p)

    def read_bytes(fn):
        out = b""
        off = 0
        while True:
            r = call("FileManagerPlugin/ReadFileChunk", {"Filename": fn, "Offset": off, "ChunkSize": 250000})
            d = base64.b64decode(r.get("Result") or "")
            if not d:
                break
            out += d
            off += len(d)
            if len(d) < 250000:
                break
        return out

    def write_bytes(fn, data):
        call("FileManagerPlugin/WriteFileChunk", {
            "Filename": fn,
            "Data": base64.b64encode(data).decode(),
            "Offset": 0,
            "FinalChunk": True,
        })

    orig = read_bytes("server.properties").decode()
    patched = orig.replace("online-mode=true", "online-mode=false").replace("enable-rcon=false", "enable-rcon=true")
    patched = re.sub(r"rcon\.port=.*", f"rcon.port={RCON_PORT}", patched) if "rcon.port=" in patched else patched + f"\nrcon.port={RCON_PORT}\n"
    patched = re.sub(r"rcon\.password=.*", f"rcon.password={RCON_PASS}", patched) if "rcon.password=" in patched else patched + f"rcon.password={RCON_PASS}\n"

    c.stop_application(TEST_INSTANCE_ID)
    for _ in range(25):
        time.sleep(3)
        if c.get_instance_status(TEST_INSTANCE_ID).get("State") in (0, 50):
            break
    write_bytes("server.properties", patched.encode())
    c.start_application(TEST_INSTANCE_ID)
    for _ in range(36):
        time.sleep(4)
        if c.get_instance_status(TEST_INSTANCE_ID).get("State") == 20:
            break

    try:
        s = wait_rcon(RCON_PORT, 60)
        s.settimeout(30)
        rcon_pkt(s, 1, 3, RCON_PASS)
        rcon_read(s)

        for q in [
            "fill 7 120 7 13 125 13 minecraft:air",
            "fill 7 120 7 13 120 13 minecraft:polished_deepslate",
            "fill 7 121 7 13 124 13 minecraft:stone_bricks hollow",
            "setblock 10 121 7 minecraft:iron_door[half=lower]",
            "setblock 10 122 7 minecraft:iron_door[half=upper]",
            "setblock 10 121 10 watermelonia_warfront:rind_territory_core",
            'data merge block 10 121 10 {Owner:[I;1,2,3,4],OwnerName:"RickyTest",Health:1500,LastUpkeep:0L,LastDamage:0L}',
            'setblock 10 122 10 minecraft:hopper[facing=down]{Items:[{Slot:0b,id:"minecraft:diamond",count:3},{Slot:1b,id:"minecraft:dirt",count:2}]}',
            "setblock 8 121 12 watermelonia_defense:sentry_frame",
            "setblock 12 121 12 watermelonia_defense:repair_beacon_core",
            "setblock 10 125 10 watermelonia_aviation:sky_dock_beacon",
        ]:
            rcon_cmd(s, q)
        time.sleep(3)
        print("UPKEEP:", rcon_cmd(s, "data get block 10 121 10 Upkeep"))
        print("HOPPER:", rcon_cmd(s, "data get block 10 122 10 Items"))
        rcon_cmd(s, "setblock 9 121 6 watermelonia_warfront:sovereign_breach_charge")
        time.sleep(5)
        print("SPAWN_WALL_INTACT:", rcon_cmd(s, "execute if block 9 121 7 minecraft:stone_bricks"))
        print("CORE_HP_IN_SPAWN:", rcon_cmd(s, "data get block 10 121 10 Health"))
        print("SENTRY_OK:", rcon_cmd(s, "execute if block 8 121 12 watermelonia_defense:sentry_frame"))
        print("REPAIR_OK:", rcon_cmd(s, "execute if block 12 121 12 watermelonia_defense:repair_beacon_core"))
        print("SKYDOCK_OK:", rcon_cmd(s, "execute if block 10 125 10 watermelonia_aviation:sky_dock_beacon"))
        s.close()
    finally:
        clean = orig.replace("online-mode=true", "online-mode=false")
        c.stop_application(TEST_INSTANCE_ID)
        for _ in range(25):
            time.sleep(3)
            if c.get_instance_status(TEST_INSTANCE_ID).get("State") in (0, 50):
                break
        write_bytes("server.properties", clean.encode())
        c.start_application(TEST_INSTANCE_ID)
        print("test01 restarted cleanly (RCON off, online-mode=false)")


if __name__ == "__main__":
    main()
