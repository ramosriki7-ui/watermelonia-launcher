/**
 * Watermelonia Warfront — Live Territory & Flying Ship Radar (fetches territories.json)
 * Can be embedded directly on watermelonia.org/map/ or opened via warfront-territories.html.
 */
(function () {
  const TIER_COLORS = { 1: "#f59e0b", 2: "#93c5fd", 3: "#34d399", 4: "#fb7185" };
  const TIER_NAMES = { 1: "Rind", 2: "Melon Alloy", 3: "Seed-Forged", 4: "Sovereign" };

  async function refresh() {
    const listEl = document.getElementById("wf-list");
    const countEl = document.getElementById("wf-count");
    if (!listEl) return;
    try {
      const res = await fetch("./territories.json?t=" + Date.now(), { cache: "no-store" });
      if (!res.ok) throw new Error("HTTP " + res.status);
      const data = await res.json();
      if (countEl) countEl.textContent = data.length + " active";
      if (!data.length) {
        listEl.innerHTML = '<div class="wf-empty">No active territory cores loaded yet.</div>';
        return;
      }
      listEl.innerHTML = data.map((t) => {
        const pct = t.maxHp > 0 ? Math.max(0, Math.min(100, Math.round((t.hp / t.maxHp) * 100))) : 0;
        const color = TIER_COLORS[t.tier] || "#34d399";
        const stateBadge = t.breached
          ? '<span class="wf-badge wf-red">BREACHED</span>'
          : (t.decaying ? '<span class="wf-badge wf-gold">DECAYING</span>' : '<span class="wf-badge wf-green">SECURE</span>');
        const shipBadge = t.mobile ? '<span class="wf-badge wf-cyan">SHIP</span>' : "";
        return `
          <div class="wf-card" style="border-left-color:${color}">
            <div class="wf-top">
              <strong>${escapeHtml(t.owner || "Unclaimed")}</strong>
              <span>${shipBadge}${stateBadge}</span>
            </div>
            <div class="wf-meta">
              T${t.tier} ${TIER_NAMES[t.tier] || ""} · r=${t.radius}m · (${t.x}, ${t.y}, ${t.z}) · ${t.members} member(s)
            </div>
            <div class="wf-bar"><div class="wf-fill" style="width:${pct}%;background:${t.breached ? "#ef4444" : color}"></div></div>
            <div class="wf-foot">HP ${t.hp}/${t.maxHp} (${pct}%) · Upkeep: <b>${t.upkeepDays}d</b></div>
          </div>`;
      }).join("");
    } catch (err) {
      listEl.innerHTML = '<div class="wf-empty">Waiting for live territories.json (' + escapeHtml(String(err.message || err)) + ')</div>';
    }
  }

  function escapeHtml(s) {
    return String(s).replace(/[&<>"']/g, (c) => ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
  }

  refresh();
  setInterval(refresh, 30000);
})();
