namespace BlackHoleUniverse.Web;

/// <summary>
/// Tek dosyalik, harici bagimliligi olmayan canli panel.
/// Veri /api/state ucundan saniyede bir cekilir.
/// </summary>
public static class DashboardPage
{
    public const string Html = """
        <!doctype html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>BlackHole Universe — Live</title>
          <style>
            :root {
              color-scheme: dark;
              --bg: #05070f;
              --panel: rgba(14, 20, 38, 0.72);
              --panel-strong: rgba(18, 26, 48, 0.92);
              --border: rgba(148, 163, 184, 0.14);
              --border-bright: rgba(148, 163, 184, 0.28);
              --text: #e6edf7;
              --muted: #8b9bb4;
              --faint: #5b6b84;
              --cyan: #5eead4;
              --blue: #60a5fa;
              --violet: #a78bfa;
              --green: #4ade80;
              --lime: #a3e635;
              --pink: #f472b6;
              --amber: #fbbf24;
              --rose: #fb7185;
              --radius: 18px;
              --mono: ui-monospace, SFMono-Regular, Menlo, Consolas, "Liberation Mono", monospace;
              --sans: ui-sans-serif, system-ui, -apple-system, "Segoe UI", Roboto, sans-serif;
            }

            * { box-sizing: border-box; }

            html, body {
              margin: 0;
              min-height: 100%;
              background: var(--bg);
              color: var(--text);
              font-family: var(--sans);
            }

            body {
              background:
                radial-gradient(900px 520px at 12% -8%, rgba(45, 212, 191, 0.10), transparent 65%),
                radial-gradient(800px 520px at 92% 4%, rgba(139, 92, 246, 0.13), transparent 62%),
                radial-gradient(700px 620px at 50% 110%, rgba(56, 189, 248, 0.07), transparent 70%),
                var(--bg);
              padding: 28px 22px 46px;
            }

            body::before {
              content: "";
              position: fixed;
              inset: 0;
              pointer-events: none;
              opacity: 0.55;
              background-image:
                radial-gradient(1px 1px at 12% 22%, rgba(255,255,255,.65), transparent),
                radial-gradient(1px 1px at 28% 68%, rgba(255,255,255,.45), transparent),
                radial-gradient(1px 1px at 44% 12%, rgba(255,255,255,.55), transparent),
                radial-gradient(1px 1px at 63% 46%, rgba(255,255,255,.5), transparent),
                radial-gradient(1px 1px at 74% 80%, rgba(255,255,255,.42), transparent),
                radial-gradient(1px 1px at 89% 30%, rgba(255,255,255,.6), transparent),
                radial-gradient(1px 1px at 8% 88%, rgba(255,255,255,.4), transparent),
                radial-gradient(1px 1px at 52% 92%, rgba(255,255,255,.5), transparent);
            }

            main {
              width: min(1360px, 100%);
              margin: 0 auto;
              position: relative;
              z-index: 1;
            }

            .topbar {
              display: flex;
              align-items: center;
              justify-content: space-between;
              gap: 18px;
              flex-wrap: wrap;
              margin-bottom: 20px;
            }

            .brand {
              display: flex;
              align-items: center;
              gap: 14px;
            }

            .logo {
              width: 46px;
              height: 46px;
              display: grid;
              place-items: center;
              border-radius: 14px;
              color: #06121a;
              font-size: 25px;
              background: radial-gradient(circle at 32% 28%, #a7f3d0, #22d3ee 46%, #6366f1 100%);
              box-shadow: 0 0 30px rgba(34, 211, 238, 0.32);
            }

            h1 {
              margin: 0;
              font-size: clamp(18px, 2vw, 25px);
              letter-spacing: 0.16em;
              font-weight: 700;
            }

            .brand p {
              margin: 3px 0 0;
              color: var(--muted);
              font-size: 12px;
              letter-spacing: 0.12em;
              text-transform: uppercase;
            }

            .live {
              display: flex;
              align-items: center;
              gap: 10px;
              padding: 9px 14px;
              border: 1px solid var(--border);
              border-radius: 999px;
              background: rgba(7, 11, 22, 0.7);
              font-family: var(--mono);
              font-size: 12px;
              color: var(--muted);
              white-space: nowrap;
            }

            .dot {
              width: 8px;
              height: 8px;
              border-radius: 50%;
              background: var(--faint);
              box-shadow: 0 0 0 4px rgba(91, 107, 132, 0.12);
            }

            .live.online .dot {
              background: var(--green);
              box-shadow: 0 0 0 4px rgba(74, 222, 128, 0.14), 0 0 14px rgba(74, 222, 128, 0.8);
              animation: pulse 1.8s ease-in-out infinite;
            }

            .live.offline .dot {
              background: var(--rose);
              box-shadow: 0 0 0 4px rgba(251, 113, 133, 0.13);
            }

            @keyframes pulse {
              0%, 100% { opacity: 1; }
              50% { opacity: 0.45; }
            }

            .hero {
              display: grid;
              grid-template-columns: minmax(0, 1.15fr) minmax(0, 1.6fr);
              gap: 16px;
              padding: 22px;
              margin-bottom: 16px;
              border: 1px solid var(--border);
              border-radius: var(--radius);
              background:
                radial-gradient(600px 240px at 8% 0%, rgba(94, 234, 212, 0.1), transparent 72%),
                radial-gradient(500px 240px at 96% 100%, rgba(167, 139, 250, 0.12), transparent 72%),
                var(--panel);
              box-shadow: 0 24px 70px rgba(0, 0, 0, 0.35), inset 0 1px 0 rgba(255, 255, 255, 0.04);
              backdrop-filter: blur(12px);
            }

            .eyebrow {
              display: block;
              color: var(--muted);
              font-size: 11px;
              letter-spacing: 0.18em;
              margin-bottom: 8px;
            }

            .epoch {
              font-size: clamp(30px, 4.2vw, 54px);
              line-height: 1;
              font-weight: 700;
              letter-spacing: -0.02em;
              background: linear-gradient(92deg, #f8fafc 8%, #5eead4 55%, #a78bfa 100%);
              -webkit-background-clip: text;
              background-clip: text;
              color: transparent;
            }

            .epoch-sub {
              max-width: 48ch;
              margin-top: 10px;
              color: var(--muted);
              font-size: 14px;
              line-height: 1.5;
            }

            .hero-stats {
              display: grid;
              grid-template-columns: repeat(4, minmax(0, 1fr));
              gap: 10px;
              align-content: center;
            }

            .stat {
              min-width: 0;
              padding: 13px 14px;
              border: 1px solid var(--border);
              border-radius: 13px;
              background: rgba(6, 10, 21, 0.52);
            }

            .stat span {
              display: block;
              color: var(--faint);
              font-size: 10px;
              letter-spacing: 0.13em;
              text-transform: uppercase;
              white-space: nowrap;
              overflow: hidden;
              text-overflow: ellipsis;
            }

            .stat strong {
              display: block;
              margin-top: 7px;
              font-family: var(--mono);
              font-size: clamp(18px, 2vw, 26px);
              font-weight: 600;
              line-height: 1;
              overflow-wrap: anywhere;
            }

            .stat small {
              display: block;
              margin-top: 5px;
              color: var(--faint);
              font-size: 10px;
            }

            .epoch-rail {
              display: grid;
              grid-template-columns: repeat(7, minmax(80px, 1fr));
              gap: 8px;
              margin-bottom: 16px;
              overflow-x: auto;
              padding-bottom: 2px;
            }

            .epoch-node {
              position: relative;
              padding: 10px 11px;
              border: 1px solid var(--border);
              border-radius: 12px;
              background: rgba(9, 14, 27, 0.58);
              color: var(--faint);
              min-width: 96px;
            }

            .epoch-node span {
              display: block;
              font-family: var(--mono);
              font-size: 9px;
              letter-spacing: 0.16em;
              margin-bottom: 4px;
            }

            .epoch-node strong {
              display: block;
              font-size: 11px;
              font-weight: 600;
              white-space: nowrap;
            }

            .epoch-node.done {
              color: var(--muted);
              border-color: rgba(94, 234, 212, 0.2);
            }

            .epoch-node.active {
              color: var(--text);
              border-color: rgba(94, 234, 212, 0.66);
              background: linear-gradient(145deg, rgba(45, 212, 191, 0.16), rgba(99, 102, 241, 0.1));
              box-shadow: 0 0 24px rgba(45, 212, 191, 0.12);
            }

            .epoch-node.active::after {
              content: "";
              position: absolute;
              left: 12px;
              right: 12px;
              bottom: -1px;
              height: 2px;
              border-radius: 2px;
              background: linear-gradient(90deg, var(--cyan), var(--violet));
            }

            .kpis {
              display: grid;
              grid-template-columns: repeat(8, minmax(0, 1fr));
              gap: 10px;
              margin-bottom: 16px;
            }

            .kpi {
              padding: 14px;
              border: 1px solid var(--border);
              border-radius: 14px;
              background: var(--panel);
              box-shadow: inset 0 1px 0 rgba(255, 255, 255, 0.03);
              min-width: 0;
            }

            .kpi .label {
              color: var(--muted);
              font-size: 10px;
              letter-spacing: 0.1em;
              text-transform: uppercase;
              white-space: nowrap;
              overflow: hidden;
              text-overflow: ellipsis;
            }

            .kpi .value {
              margin-top: 8px;
              font-family: var(--mono);
              font-size: clamp(20px, 2.2vw, 28px);
              font-weight: 600;
              line-height: 1;
              white-space: nowrap;
              overflow: hidden;
              text-overflow: ellipsis;
            }

            .kpi .sub {
              margin-top: 6px;
              color: var(--faint);
              font-size: 10px;
              white-space: nowrap;
              overflow: hidden;
              text-overflow: ellipsis;
            }

            .kpi::before {
              content: "";
              display: block;
              width: 26px;
              height: 2px;
              border-radius: 2px;
              margin-bottom: 10px;
              background: var(--accent, var(--cyan));
              box-shadow: 0 0 12px var(--accent, var(--cyan));
              opacity: 0.85;
            }

            .grid {
              display: grid;
              grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
              gap: 14px;
              margin-bottom: 16px;
            }

            .grid.two {
              grid-template-columns: repeat(auto-fit, minmax(360px, 1fr));
            }

            .card {
              border: 1px solid var(--border);
              border-radius: var(--radius);
              background: var(--panel);
              box-shadow: 0 18px 46px rgba(0, 0, 0, 0.22), inset 0 1px 0 rgba(255, 255, 255, 0.03);
              backdrop-filter: blur(10px);
              overflow: hidden;
            }

            .card-head {
              display: flex;
              align-items: center;
              justify-content: space-between;
              gap: 12px;
              padding: 15px 17px 10px;
            }

            .card-head h2 {
              margin: 0;
              font-size: 13px;
              letter-spacing: 0.08em;
              text-transform: uppercase;
              color: #cbd5e1;
              font-weight: 600;
            }

            .card-head .hint {
              color: var(--faint);
              font-family: var(--mono);
              font-size: 10px;
              text-align: right;
            }

            .legend {
              display: flex;
              align-items: center;
              gap: 10px;
              flex-wrap: wrap;
              justify-content: flex-end;
              font-size: 10px;
              color: var(--muted);
            }

            .legend i {
              display: inline-block;
              width: 7px;
              height: 7px;
              border-radius: 50%;
              margin-right: 4px;
              vertical-align: 1px;
            }

            .chart-wrap {
              padding: 0 10px 10px;
            }

            canvas {
              display: block;
              width: 100%;
              height: 215px;
            }

            .gauges {
              display: grid;
              gap: 12px;
              padding: 4px 17px 18px;
            }

            .gauge-top {
              display: flex;
              align-items: baseline;
              justify-content: space-between;
              gap: 12px;
              margin-bottom: 6px;
            }

            .gauge-top span {
              color: var(--muted);
              font-size: 11px;
            }

            .gauge-top strong {
              font-family: var(--mono);
              font-size: 12px;
              font-weight: 500;
            }

            .track {
              height: 7px;
              border-radius: 999px;
              background: rgba(148, 163, 184, 0.12);
              overflow: hidden;
            }

            .fill {
              height: 100%;
              border-radius: inherit;
              width: 0;
              background: var(--bar, var(--cyan));
              box-shadow: 0 0 14px var(--bar, var(--cyan));
              transition: width 0.7s cubic-bezier(0.2, 0.8, 0.2, 1);
            }

            .badge {
              display: inline-flex;
              align-items: center;
              gap: 6px;
              padding: 5px 9px;
              border-radius: 999px;
              border: 1px solid var(--border);
              background: rgba(148, 163, 184, 0.07);
              color: var(--muted);
              font-family: var(--mono);
              font-size: 10px;
              white-space: nowrap;
            }

            .badge.good {
              color: var(--green);
              border-color: rgba(74, 222, 128, 0.3);
              background: rgba(74, 222, 128, 0.08);
            }

            .bh-list {
              padding: 2px 17px 18px;
              display: grid;
              gap: 9px;
            }

            .bh-row {
              display: flex;
              align-items: center;
              justify-content: space-between;
              gap: 14px;
              padding: 10px 12px;
              border: 1px solid var(--border);
              border-radius: 11px;
              background: rgba(6, 10, 21, 0.46);
            }

            .bh-row strong {
              font-family: var(--mono);
              font-size: 12px;
              font-weight: 600;
              color: var(--amber);
            }

            .bh-row .bh-sub {
              display: block;
              margin-top: 3px;
              color: var(--faint);
              font-family: var(--mono);
              font-size: 9px;
            }

            .bh-mass {
              font-family: var(--mono);
              font-size: 13px;
              white-space: nowrap;
            }

            .bh-mass small {
              color: var(--faint);
              font-size: 9px;
            }

            .empty {
              padding: 24px 18px;
              color: var(--faint);
              font-size: 12px;
              line-height: 1.5;
            }

            .table-wrap {
              overflow-x: auto;
              padding: 0 8px 10px;
            }

            table {
              width: 100%;
              border-collapse: collapse;
              font-size: 12px;
            }

            th {
              padding: 8px 10px;
              color: var(--faint);
              font-size: 9px;
              letter-spacing: 0.12em;
              text-transform: uppercase;
              text-align: left;
              border-bottom: 1px solid var(--border);
              white-space: nowrap;
            }

            td {
              padding: 9px 10px;
              border-bottom: 1px solid rgba(148, 163, 184, 0.07);
              white-space: nowrap;
            }

            tr:last-child td { border-bottom: 0; }

            td.num {
              font-family: var(--mono);
              text-align: right;
            }

            .species-name {
              display: flex;
              align-items: center;
              gap: 8px;
            }

            .species-name i {
              width: 7px;
              height: 7px;
              border-radius: 50%;
              background: var(--violet);
              box-shadow: 0 0 10px var(--violet);
              flex: none;
            }

            .species-name small {
              display: block;
              color: var(--faint);
              font-family: var(--mono);
              font-size: 9px;
              margin-top: 2px;
            }

            .tag {
              display: inline-block;
              padding: 3px 7px;
              border-radius: 999px;
              font-size: 9px;
              letter-spacing: 0.05em;
              border: 1px solid transparent;
            }

            .tag.producer {
              color: var(--green);
              background: rgba(74, 222, 128, 0.09);
              border-color: rgba(74, 222, 128, 0.24);
            }

            .tag.herbivore {
              color: var(--blue);
              background: rgba(96, 165, 250, 0.09);
              border-color: rgba(96, 165, 250, 0.24);
            }

            .tag.carnivore {
              color: var(--rose);
              background: rgba(251, 113, 133, 0.09);
              border-color: rgba(251, 113, 133, 0.24);
            }

            .events {
              list-style: none;
              margin: 0;
              padding: 0 17px 15px;
              display: grid;
              gap: 0;
              max-height: 390px;
              overflow: auto;
            }

            .events li {
              display: grid;
              grid-template-columns: 82px minmax(0, 1fr);
              gap: 12px;
              padding: 9px 4px;
              border-bottom: 1px solid rgba(148, 163, 184, 0.07);
              align-items: start;
            }

            .events li:last-child { border-bottom: 0; }

            .event-age {
              color: var(--faint);
              font-family: var(--mono);
              font-size: 10px;
              padding-top: 1px;
              white-space: nowrap;
            }

            .event-age small {
              display: block;
              font-size: 8px;
              opacity: 0.65;
            }

            .event-msg {
              color: var(--muted);
              font-size: 12px;
              line-height: 1.45;
              overflow-wrap: anywhere;
            }

            .events li.hot .event-msg { color: var(--amber); }
            .events li.life .event-msg { color: var(--green); }
            .events li.death .event-msg { color: var(--rose); }

            footer {
              display: flex;
              justify-content: space-between;
              gap: 16px;
              flex-wrap: wrap;
              margin-top: 18px;
              color: var(--faint);
              font-size: 10px;
              font-family: var(--mono);
            }

            footer a {
              color: var(--muted);
              text-decoration: none;
            }

            footer a:hover { color: var(--cyan); }

            @media (max-width: 1120px) {
              .kpis { grid-template-columns: repeat(4, minmax(0, 1fr)); }
            }

            @media (max-width: 820px) {
              body { padding: 18px 13px 34px; }
              .hero { grid-template-columns: 1fr; }
              .hero-stats { grid-template-columns: repeat(2, minmax(0, 1fr)); }
              .kpis { grid-template-columns: repeat(2, minmax(0, 1fr)); }
            }

            @media (max-width: 440px) {
              .hero-stats { grid-template-columns: 1fr; }
              .epoch-rail { grid-template-columns: repeat(7, 110px); }
            }
          </style>
        </head>
        <body>
          <main>
            <header class="topbar">
              <div class="brand">
                <div class="logo">◉</div>
                <div>
                  <h1>BLACKHOLE UNIVERSE</h1>
                  <p>live simulation telemetry</p>
                </div>
              </div>
              <div class="live" id="live">
                <span class="dot"></span>
                <span id="conn">connecting</span>
                <span id="clock">—</span>
              </div>
            </header>

            <section class="hero">
              <div>
                <span class="eyebrow">CURRENT EPOCH</span>
                <div class="epoch" id="epoch">—</div>
                <div class="epoch-sub" id="epochDesc">Waiting for the first snapshot…</div>
              </div>
              <div class="hero-stats">
                <div class="stat">
                  <span>Universe age</span>
                  <strong id="age">—</strong>
                  <small>million years</small>
                </div>
                <div class="stat">
                  <span>Temperature</span>
                  <strong id="temp">—</strong>
                  <small>kelvin</small>
                </div>
                <div class="stat">
                  <span>Tick</span>
                  <strong id="tick">—</strong>
                  <small>physics steps</small>
                </div>
                <div class="stat">
                  <span>Expansion</span>
                  <strong id="scale">—</strong>
                  <small id="redshift">scale factor</small>
                </div>
              </div>
            </section>

            <section class="epoch-rail" id="epochRail"></section>

            <section class="kpis" id="kpis"></section>

            <section class="grid">
              <article class="card">
                <div class="card-head">
                  <h2>Life</h2>
                  <span class="legend">
                    <span><i style="background:#5eead4"></i>cells</span>
                    <span><i style="background:#c084fc"></i>species</span>
                  </span>
                </div>
                <div class="chart-wrap"><canvas id="lifeChart"></canvas></div>
              </article>

              <article class="card">
                <div class="card-head">
                  <h2>Matter &amp; chemistry</h2>
                  <span class="legend">
                    <span><i style="background:#60a5fa"></i>atoms</span>
                    <span><i style="background:#a78bfa"></i>molecules</span>
                    <span><i style="background:#4ade80"></i>organic</span>
                  </span>
                </div>
                <div class="chart-wrap"><canvas id="matterChart"></canvas></div>
              </article>

              <article class="card">
                <div class="card-head">
                  <h2>Temperature</h2>
                  <span class="legend">
                    <span><i style="background:#fbbf24"></i>kelvin · log scale</span>
                  </span>
                </div>
                <div class="chart-wrap"><canvas id="tempChart"></canvas></div>
              </article>
            </section>

            <section class="grid two">
              <article class="card">
                <div class="card-head">
                  <h2>Environment</h2>
                  <span class="badge" id="habitBadge">—</span>
                </div>
                <div class="gauges" id="gauges"></div>
              </article>

              <article class="card">
                <div class="card-head">
                  <h2>Black holes</h2>
                  <span class="hint" id="bhCount">none yet</span>
                </div>
                <div class="bh-list" id="blackholes">
                  <div class="empty">No black holes yet. Remnants above 15 solar masses collapse into one.</div>
                </div>
              </article>
            </section>

            <section class="card" style="margin-bottom:16px">
              <div class="card-head">
                <h2>Dominant species</h2>
                <span class="hint" id="speciesMeta">life has not started</span>
              </div>
              <div class="table-wrap">
                <table>
                  <thead>
                    <tr>
                      <th>Species</th>
                      <th>Trophic level</th>
                      <th style="text-align:right">Count</th>
                      <th style="text-align:right">Gen</th>
                      <th style="text-align:right">Avg energy</th>
                      <th style="text-align:right">Avg fitness</th>
                      <th style="text-align:right">Avg size</th>
                    </tr>
                  </thead>
                  <tbody id="speciesBody">
                    <tr><td colspan="7" class="empty">Waiting for life to emerge…</td></tr>
                  </tbody>
                </table>
              </div>
            </section>

            <section class="card">
              <div class="card-head">
                <h2>Event log</h2>
                <span class="hint">newest first</span>
              </div>
              <ol class="events" id="events">
                <li><div class="event-age">—</div><div class="event-msg">Waiting for events…</div></li>
              </ol>
            </section>

            <footer>
              <span>BlackHole Universe · localhost dashboard</span>
              <span>API: <a href="/api/state">/api/state</a> · <a href="/api/health">/api/health</a></span>
            </footer>
          </main>

          <script>
            "use strict";

            const EPOCH_DESCRIPTIONS = {
              "Inflation": "Space is expanding and the first matter has not condensed yet.",
              "Nucleosynthesis": "Fundamental particles and light elements are forming.",
              "Recombination": "Atoms form and the universe becomes transparent.",
              "First Stars": "The first stars ignite and molecules appear.",
              "Chemistry": "Organic chemistry accelerates in the cooling universe.",
              "Life": "Conditions are becoming suitable for the first cells.",
              "Evolution": "Life evolves, competes and diversifies."
            };

            const KPI_DEFINITIONS = [
              { id: "matter", label: "Matter", sub: "gas & dust", accent: "#5eead4" },
              { id: "atoms", label: "Atoms", sub: "condensed", accent: "#60a5fa" },
              { id: "molecules", label: "Molecules", sub: "synthesized", accent: "#a78bfa" },
              { id: "organic", label: "Organic", sub: "building blocks", accent: "#4ade80" },
              { id: "cells", label: "Cells", sub: "living individuals", accent: "#a3e635" },
              { id: "species", label: "Species", sub: "active populations", accent: "#f472b6" },
              { id: "blackholes", label: "Black holes", sub: "collapsed remnants", accent: "#fbbf24" },
              { id: "habitability", label: "Habitability", sub: "environment score", accent: "#22d3ee" }
            ];

            const GAUGE_DEFINITIONS = [
              { id: "habitability", label: "Habitability", max: 1, format: "percent", color: "#4ade80" },
              { id: "water", label: "Water", max: 1, format: "percent", color: "#22d3ee" },
              { id: "oxygen", label: "Oxygen", max: 1, format: "percent", color: "#60a5fa" },
              { id: "resources", label: "Resources", max: 5000, format: "number", color: "#a78bfa" },
              { id: "radiation", label: "Cosmic radiation", max: 1, format: "percent", color: "#fb7185" },
              { id: "population", label: "Population capacity", max: 1, format: "capacity", color: "#fbbf24" }
            ];

            const numberFormatter = new Intl.NumberFormat("en-US");
            let latest = null;
            let chartFrame = 0;

            function text(id, value) {
              const element = document.getElementById(id);
              if (element) element.textContent = value;
            }

            function escapeHtml(value) {
              return String(value ?? "")
                .replaceAll("&", "&amp;")
                .replaceAll("<", "&lt;")
                .replaceAll(">", "&gt;")
                .replaceAll('"', "&quot;")
                .replaceAll("'", "&#39;");
            }

            function formatNumber(value, digits = 0) {
              if (value === null || value === undefined || !Number.isFinite(Number(value)))
                return "—";
              return Number(value).toLocaleString("en-US", {
                minimumFractionDigits: digits,
                maximumFractionDigits: digits
              });
            }

            function formatAge(value) {
              if (!Number.isFinite(Number(value))) return "—";
              const age = Number(value);
              if (Math.abs(age) >= 1000) return (age / 1000).toFixed(2) + " Gyr";
              return formatNumber(age, 1) + " Myr";
            }

            function formatSci(value) {
              if (!Number.isFinite(Number(value)) || Number(value) === 0) return "0";
              return Number(value).toExponential(2).replace("e+", "e");
            }

            function percent(value) {
              if (!Number.isFinite(Number(value))) return "—";
              return Math.round(Number(value) * 100) + "%";
            }

            function setConnection(online) {
              const element = document.getElementById("live");
              element.classList.toggle("online", online);
              element.classList.toggle("offline", !online);
              text("conn", online ? "live" : "offline");
            }

            function buildStaticUi() {
              document.getElementById("kpis").innerHTML = KPI_DEFINITIONS
                .map(k => `
                  <div class="kpi" style="--accent:${k.accent}">
                    <div class="label">${k.label}</div>
                    <div class="value" id="kpi-${k.id}">—</div>
                    <div class="sub" id="kpi-sub-${k.id}">${k.sub}</div>
                  </div>
                `).join("");

              document.getElementById("gauges").innerHTML = GAUGE_DEFINITIONS
                .map(g => `
                  <div>
                    <div class="gauge-top">
                      <span>${g.label}</span>
                      <strong id="gauge-${g.id}">—</strong>
                    </div>
                    <div class="track">
                      <div class="fill" id="fill-${g.id}" style="--bar:${g.color}"></div>
                    </div>
                  </div>
                `).join("");
            }

            function render(snapshot) {
              latest = snapshot;

              const counts = snapshot.counts;
              const env = snapshot.environment;

              text("epoch", snapshot.epoch);
              text("epochDesc", EPOCH_DESCRIPTIONS[snapshot.epoch] || "The universe is changing.");
              text("age", formatAge(snapshot.age));
              text("temp", formatSci(snapshot.temperature) + " K");
              text("tick", formatNumber(snapshot.tick));
              text("scale", formatNumber(snapshot.scaleFactor, 3));
              text("redshift", "redshift z = " + formatNumber(snapshot.redshift, 3));
              text("clock", new Date(snapshot.capturedAtUtc).toLocaleTimeString());

              document.getElementById("epochRail").innerHTML = (snapshot.epochs || [])
                .map((name, index) => `
                  <div class="epoch-node ${index === snapshot.epochIndex ? "active" : ""} ${index < snapshot.epochIndex ? "done" : ""}">
                    <span>${String(index + 1).padStart(2, "0")}</span>
                    <strong>${escapeHtml(name)}</strong>
                  </div>
                `).join("");

              text("kpi-matter", formatNumber(counts.matter));
              text("kpi-atoms", formatNumber(counts.atoms));
              text("kpi-molecules", formatNumber(counts.molecules));
              text("kpi-organic", formatNumber(counts.organicMolecules));
              text("kpi-cells", formatNumber(counts.cells));
              text("kpi-species", formatNumber(counts.species));
              text("kpi-blackholes", formatNumber(counts.blackHoles));
              text("kpi-habitability", percent(env.habitability));

              text("kpi-sub-molecules", `${formatNumber(counts.organicMolecules)} organic`);
              text("kpi-sub-cells", snapshot.lifeStarted ? "life is active" : "not started");
              text("kpi-sub-species", `${formatNumber(counts.cells)} individuals`);
              text("kpi-sub-blackholes", counts.blackHoles
                ? `${formatNumber(snapshot.blackHoles.reduce((sum, b) => sum + b.mass, 0), 1)} total mass`
                : "none yet");
              text("kpi-sub-habitability", snapshot.lifeStarted ? "life started" : "waiting for life");

              renderGauges(snapshot);
              renderBlackHoles(snapshot);
              renderSpecies(snapshot);
              renderEvents(snapshot);
              scheduleCharts();
            }

            function renderGauges(snapshot) {
              const env = snapshot.environment;
              const counts = snapshot.counts;

              const values = {
                habitability: env.habitability,
                water: env.water,
                oxygen: env.oxygen,
                resources: env.resourceLevel,
                radiation: env.radiation,
                population: env.carryingCapacity > 0
                  ? Math.min(1, counts.cells / env.carryingCapacity)
                  : 0
              };

              for (const gauge of GAUGE_DEFINITIONS) {
                const value = values[gauge.id];
                const ratio = gauge.id === "resources"
                  ? Math.min(1, value / gauge.max)
                  : Math.min(1, Math.max(0, value / gauge.max));

                document.getElementById(`fill-${gauge.id}`).style.width =
                  (ratio * 100).toFixed(1) + "%";

                let label;
                if (gauge.format === "percent") label = percent(value);
                else if (gauge.format === "capacity") {
                  label = `${formatNumber(counts.cells)} / ${formatNumber(env.carryingCapacity)}`;
                } else {
                  label = `${formatNumber(value)} / ${formatNumber(gauge.max)}`;
                }

                text(`gauge-${gauge.id}`, label);
              }

              const badge = document.getElementById("habitBadge");
              const hab = Number(env.habitability);
              badge.classList.toggle("good", hab >= 0.15);
              badge.textContent = hab >= 0.5
                ? "HABITABLE"
                : hab >= 0.15
                  ? "MARGINAL"
                  : "HOSTILE";
            }

            function renderBlackHoles(snapshot) {
              const list = snapshot.blackHoles || [];
              const container = document.getElementById("blackholes");

              text("bhCount", list.length
                ? `${list.length} detected`
                : "none yet");

              if (!list.length) {
                container.innerHTML =
                  '<div class="empty">No black holes yet. Remnants above 15 solar masses collapse into one.</div>';
                return;
              }

              container.innerHTML = list.slice(0, 6).map(b => `
                <div class="bh-row">
                  <div>
                    <strong>BH-${b.id}</strong>
                    <span class="bh-sub">formed at ${escapeHtml(formatAge(b.formedAtAge))} · R<sub>s</sub> ${escapeHtml(formatSci(b.schwarzschildRadius))} m · T<sub>H</sub> ${escapeHtml(formatSci(b.hawkingTemperature))} K</span>
                  </div>
                  <div class="bh-mass">${escapeHtml(formatNumber(b.mass, 1))} <small>M☉</small></div>
                </div>
              `).join("");
            }

            function trophicInfo(population) {
              if (population.isProducer)
                return { label: "Producer", className: "producer" };
              if (population.trophicLevel === "EtcIl")
                return { label: "Carnivore", className: "carnivore" };
              return { label: "Herbivore", className: "herbivore" };
            }

            function renderSpecies(snapshot) {
              const populations = snapshot.populations || [];
              const body = document.getElementById("speciesBody");

              text("speciesMeta", populations.length
                ? `${formatNumber(snapshot.counts.species)} active species`
                : "life has not started");

              if (!populations.length) {
                body.innerHTML =
                  '<tr><td colspan="7" class="empty">Waiting for the first cells to emerge from organic chemistry…</td></tr>';
                return;
              }

              body.innerHTML = populations.slice(0, 12).map(p => {
                const trophic = trophicInfo(p);
                return `
                  <tr>
                    <td>
                      <div class="species-name">
                        <i></i>
                        <div>
                          ${escapeHtml(p.name)}
                          <small>${escapeHtml(p.speciesKey)}</small>
                        </div>
                      </div>
                    </td>
                    <td><span class="tag ${trophic.className}">${trophic.label}</span></td>
                    <td class="num">${escapeHtml(formatNumber(p.count))}</td>
                    <td class="num">${escapeHtml(formatNumber(p.generation))}</td>
                    <td class="num">${escapeHtml(formatNumber(p.averageEnergy, 1))}</td>
                    <td class="num">${escapeHtml(formatNumber(p.averageFitness, 1))}</td>
                    <td class="num">${escapeHtml(formatNumber(p.averageSize, 2))}</td>
                  </tr>
                `;
              }).join("");
            }

            function eventClass(message) {
              const value = String(message).toLowerCase();
              if (value.includes("kara delik") || value.includes("black hole")) return "hot";
              if (value.includes("yasam") || value.includes("hucre")) return "life";
              if (value.includes("yok olus") || value.includes("extinct")) return "death";
              return "";
            }

            function renderEvents(snapshot) {
              const events = snapshot.events || [];
              const list = document.getElementById("events");

              if (!events.length) {
                list.innerHTML =
                  '<li><div class="event-age">—</div><div class="event-msg">No events yet.</div></li>';
                return;
              }

              list.innerHTML = events.map(e => `
                <li class="${eventClass(e.message)}">
                  <div class="event-age">
                    ${escapeHtml(formatNumber(e.universeAge, 1))}
                    <small>Myr</small>
                  </div>
                  <div class="event-msg">${escapeHtml(e.message)}</div>
                </li>
              `).join("");
            }

            function scheduleCharts() {
              if (chartFrame) return;
              chartFrame = requestAnimationFrame(() => {
                chartFrame = 0;
                drawAllCharts();
              });
            }

            function drawAllCharts() {
              if (!latest) return;
              const history = latest.history || [];

              drawChart(
                document.getElementById("lifeChart"),
                history,
                [
                  { key: "cells", color: "#5eead4" },
                  { key: "species", color: "#c084fc" }
                ],
                { minZero: true }
              );

              drawChart(
                document.getElementById("matterChart"),
                history,
                [
                  { key: "atoms", color: "#60a5fa" },
                  { key: "molecules", color: "#a78bfa" },
                  { key: "organicMolecules", color: "#4ade80" }
                ],
                { minZero: true }
              );

              drawChart(
                document.getElementById("tempChart"),
                history,
                [{ key: "temperature", color: "#fbbf24" }],
                { log: true }
              );
            }

            function drawChart(canvas, data, series, options = {}) {
              if (!canvas) return;

              const rect = canvas.getBoundingClientRect();
              const width = Math.max(240, rect.width || canvas.clientWidth || 300);
              const height = Math.max(150, rect.height || 215);
              const dpr = window.devicePixelRatio || 1;
              const pixelWidth = Math.floor(width * dpr);
              const pixelHeight = Math.floor(height * dpr);

              if (canvas.width !== pixelWidth || canvas.height !== pixelHeight) {
                canvas.width = pixelWidth;
                canvas.height = pixelHeight;
              }

              const ctx = canvas.getContext("2d");
              ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
              ctx.clearRect(0, 0, width, height);

              const padding = { left: 42, right: 12, top: 12, bottom: 24 };
              const plotWidth = Math.max(10, width - padding.left - padding.right);
              const plotHeight = Math.max(10, height - padding.top - padding.bottom);

              const values = [];
              for (const item of data) {
                for (const line of series) {
                  const raw = Number(item[line.key]);
                  if (Number.isFinite(raw)) values.push(raw);
                }
              }

              if (!values.length) {
                ctx.fillStyle = "rgba(139, 155, 180, 0.55)";
                ctx.font = '11px ui-monospace, SFMono-Regular, Menlo, Consolas, monospace';
                ctx.textAlign = "center";
                ctx.fillText("waiting for data…", width / 2, height / 2);
                return;
              }

              const transform = options.log
                ? value => Math.log10(Math.max(Number(value), 1e-9))
                : value => Number(value);
              const inverse = options.log
                ? value => Math.pow(10, value)
                : value => value;

              let min;
              let max;

              const transformed = values.map(transform);
              min = Math.min(...transformed);
              max = Math.max(...transformed);

              if (options.minZero && !options.log) min = 0;
              if (max === min) {
                max += Math.abs(max || 1) * 0.2;
                min = options.minZero ? 0 : min - Math.abs(min || 1) * 0.2;
              } else if (!options.log) {
                max *= 1.08;
              } else {
                const span = max - min;
                min -= span * 0.08;
                max += span * 0.08;
              }

              const xFor = index => data.length <= 1
                ? padding.left + plotWidth / 2
                : padding.left + (index / (data.length - 1)) * plotWidth;
              const yFor = value => {
                const t = transform(value);
                const ratio = (t - min) / (max - min || 1);
                return padding.top + (1 - ratio) * plotHeight;
              };

              ctx.lineWidth = 1;
              ctx.strokeStyle = "rgba(148, 163, 184, 0.11)";
              ctx.fillStyle = "rgba(139, 155, 180, 0.7)";
              ctx.font = '10px ui-monospace, SFMono-Regular, Menlo, Consolas, monospace';
              ctx.textAlign = "right";
              ctx.textBaseline = "middle";

              for (let i = 0; i <= 4; i++) {
                const y = padding.top + (i / 4) * plotHeight;
                ctx.beginPath();
                ctx.moveTo(padding.left, y);
                ctx.lineTo(padding.left + plotWidth, y);
                ctx.stroke();

                const value = inverse(max - ((max - min) * i) / 4);
                ctx.fillText(
                  options.log ? formatSci(value) : formatCompact(value),
                  padding.left - 7,
                  y
                );
              }

              ctx.textAlign = "left";
              ctx.textBaseline = "alphabetic";
              if (data.length) {
                const labels = [
                  { index: 0, align: "left" },
                  { index: Math.floor((data.length - 1) / 2), align: "center" },
                  { index: data.length - 1, align: "right" }
                ];

                for (const label of labels) {
                  const item = data[label.index];
                  if (!item) continue;
                  ctx.textAlign = label.align;
                  const x = xFor(label.index);
                  ctx.fillText(
                    formatAge(item.age),
                    x,
                    padding.top + plotHeight + 15
                  );
                }
              }

              for (const line of series) {
                const points = [];
                data.forEach((item, index) => {
                  const raw = Number(item[line.key]);
                  if (Number.isFinite(raw)) {
                    points.push({ x: xFor(index), y: yFor(raw) });
                  }
                });

                if (!points.length) continue;

                if (series.length === 1 && points.length > 1) {
                  const gradient = ctx.createLinearGradient(0, padding.top, 0, padding.top + plotHeight);
                  gradient.addColorStop(0, hexToRgba(line.color, 0.18));
                  gradient.addColorStop(1, hexToRgba(line.color, 0));

                  ctx.beginPath();
                  ctx.moveTo(points[0].x, padding.top + plotHeight);
                  for (const point of points) ctx.lineTo(point.x, point.y);
                  ctx.lineTo(points[points.length - 1].x, padding.top + plotHeight);
                  ctx.closePath();
                  ctx.fillStyle = gradient;
                  ctx.fill();
                }

                ctx.beginPath();
                points.forEach((point, index) => {
                  if (index === 0) ctx.moveTo(point.x, point.y);
                  else ctx.lineTo(point.x, point.y);
                });
                ctx.strokeStyle = line.color;
                ctx.lineWidth = 1.7;
                ctx.lineJoin = "round";
                ctx.lineCap = "round";
                ctx.shadowColor = hexToRgba(line.color, 0.45);
                ctx.shadowBlur = 7;
                ctx.stroke();
                ctx.shadowBlur = 0;

                const last = points[points.length - 1];
                ctx.beginPath();
                ctx.arc(last.x, last.y, 2.2, 0, Math.PI * 2);
                ctx.fillStyle = line.color;
                ctx.fill();
              }
            }

            function formatCompact(value) {
              if (!Number.isFinite(Number(value))) return "—";
              const number = Number(value);
              if (Math.abs(number) >= 1000000) return formatSci(number);
              if (Math.abs(number) >= 1000) return formatNumber(number / 1000, 1) + "k";
              return formatNumber(number, 0);
            }

            function hexToRgba(hex, alpha) {
              const value = hex.replace("#", "");
              const red = parseInt(value.substring(0, 2), 16);
              const green = parseInt(value.substring(2, 4), 16);
              const blue = parseInt(value.substring(4, 6), 16);
              return `rgba(${red}, ${green}, ${blue}, ${alpha})`;
            }

            async function poll() {
              try {
                const response = await fetch("/api/state", { cache: "no-store" });
                if (!response.ok) throw new Error("HTTP " + response.status);

                const snapshot = await response.json();
                render(snapshot);
                setConnection(true);
              } catch (error) {
                setConnection(false);
              } finally {
                setTimeout(poll, 1000);
              }
            }

            window.addEventListener("resize", scheduleCharts);

            buildStaticUi();
            setConnection(false);
            poll();
          </script>
        </body>
        </html>
        """;
}
