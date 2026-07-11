import { Reveal } from "./Reveal";

type Watch = { app: string; profile: string; glyph: string; state: string };

const WATCH: Watch[] = [
  { app: "valorant-win64-shipping.exe", profile: "Native 144", glyph: "V", state: "arm" },
  { app: "cs2.exe", profile: "Stretched 144", glyph: "C", state: "arm" },
  { app: "code.exe", profile: "Desktop", glyph: "VS", state: "focus" },
  { app: "obs64.exe", profile: "OBS Capture", glyph: "O", state: "launch" },
];

const STATE_LABEL: Record<string, string> = {
  arm: "On launch",
  focus: "On focus",
  launch: "On launch",
};

/**
 * Watchlist + system-tray surface. The tray popup is a faithful, real mockup —
 * the soul of a Windows tray utility lives in the notification area, not the
 * main window.
 */
export function Watchlist() {
  return (
    <section
      id="watchlist"
      className="wrap"
      style={{
        paddingTop: 72,
        paddingBottom: 72,
        borderTop: "1px solid var(--line)",
      }}
    >
      <div className="watch-split">
        <div>
          <h2 className="section-title">It watches the foreground.</h2>
          <p className="section-lead">
            Point ResSwitch at an exe. The moment it takes focus, the right display
            state is already applied — before you have read the loading screen.
          </p>

          <ul
            style={{
              listStyle: "none",
              margin: "28px 0 0",
              padding: 0,
              display: "grid",
              gap: 10,
            }}
          >
            {WATCH.map((w, i) => (
              <Reveal as="li" key={w.app} delay={i * 50} className="card hover-lift">
                <div
                  style={{
                    padding: "12px 14px",
                    display: "flex",
                    alignItems: "center",
                    gap: 12,
                  }}
                >
                  <span
                    aria-hidden="true"
                    style={{
                      width: 30,
                      height: 30,
                      borderRadius: 7,
                      display: "inline-flex",
                      alignItems: "center",
                      justifyContent: "center",
                      background: "var(--surface-2)",
                      border: "1px solid var(--line)",
                      color: "var(--ink-2)",
                      fontWeight: 700,
                      fontSize: 13,
                      flexShrink: 0,
                    }}
                  >
                    {w.glyph}
                  </span>
                  <div style={{ minWidth: 0, flex: 1 }}>
                    <div
                      className="mono"
                      style={{
                        fontSize: 12,
                        color: "var(--ink)",
                        fontWeight: 500,
                        overflow: "hidden",
                        textOverflow: "ellipsis",
                        whiteSpace: "nowrap",
                      }}
                    >
                      {w.app}
                    </div>
                    <div
                      className="mono"
                      style={{ fontSize: 11, color: "var(--ink-3)", marginTop: 2 }}
                    >
                      → {w.profile}
                    </div>
                  </div>
                  <span
                    className="mono"
                    style={{
                      fontSize: 10,
                      color: "var(--accent-ink)",
                      background: "var(--accent-wash)",
                      border: "1px solid var(--accent)",
                      borderRadius: 999,
                      padding: "2px 8px",
                      flexShrink: 0,
                    }}
                  >
                    {STATE_LABEL[w.state]}
                  </span>
                </div>
              </Reveal>
            ))}
          </ul>
        </div>

        {/* Tray popup mockup */}
        <Reveal
          delay={80}
          className="card"
          style={{ alignSelf: "start", boxShadow: "var(--shadow-md)", overflow: "hidden" }}
        >
          <div
            style={{
              display: "flex",
              alignItems: "center",
              gap: 8,
              padding: "9px 12px",
              borderBottom: "1px solid var(--line)",
              background: "var(--surface-2)",
            }}
          >
            <svg viewBox="0 0 24 24" width="18" height="18" aria-hidden="true">
              <rect x="3" y="4" width="18" height="12" rx="2" fill="none" stroke="var(--accent)" strokeWidth="1.7" />
              <path d="M9 20h6" stroke="var(--accent)" strokeWidth="1.7" strokeLinecap="round" />
              <circle cx="12" cy="10" r="2.1" fill="var(--accent)" />
            </svg>
            <span className="mono" style={{ color: "var(--ink-2)", fontSize: 12 }}>
              ResSwitch
            </span>
            <span className="mono" style={{ marginInlineStart: "auto", color: "var(--ink-3)", fontSize: 11 }}>
              tray
            </span>
          </div>

          <div style={{ padding: 10, display: "grid", gap: 6 }}>
            {WATCH.map((w) => (
              <div
                key={w.app}
                style={{
                  display: "flex",
                  alignItems: "center",
                  gap: 10,
                  padding: "9px 10px",
                  borderRadius: 8,
                  background: "var(--surface-2)",
                  border: "1px solid var(--line)",
                }}
              >
                <span
                  aria-hidden="true"
                  style={{
                    width: 24,
                    height: 24,
                    borderRadius: 6,
                    display: "inline-flex",
                    alignItems: "center",
                    justifyContent: "center",
                    background: "var(--surface)",
                    border: "1px solid var(--line-strong)",
                    color: "var(--ink-2)",
                    fontWeight: 700,
                    fontSize: 11,
                    flexShrink: 0,
                  }}
                >
                  {w.glyph}
                </span>
                <span
                  className="mono"
                  style={{ fontSize: 11, color: "var(--ink-2)", flex: 1, overflow: "hidden", textOverflow: "ellipsis", whiteSpace: "nowrap" }}
                >
                  {w.profile}
                </span>
                <svg width="12" height="12" viewBox="0 0 24 24" aria-hidden="true">
                  <path d="M9 18l6-6-6-6" fill="none" stroke="var(--ink-3)" strokeWidth="2.2" strokeLinecap="round" strokeLinejoin="round" />
                </svg>
              </div>
            ))}
          </div>

          <div
            style={{
              display: "flex",
              alignItems: "center",
              gap: 10,
              padding: "9px 12px",
              borderTop: "1px solid var(--line)",
              background: "var(--surface-2)",
            }}
          >
            <span
              style={{
                width: 7,
                height: 7,
                borderRadius: 999,
                background: "var(--ok)",
              }}
            />
            <span className="mono" style={{ fontSize: 11, color: "var(--ink-3)" }}>
              running · watching 4 apps
            </span>
          </div>
        </Reveal>
      </div>
    </section>
  );
}
