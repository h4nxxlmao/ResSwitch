import { Reveal } from "./Reveal";

const FEATURES = [
  {
    title: "Automatic profiles",
    body: "Save a complete display state, then bind it to an app. ResSwitch applies it on launch and reverts on exit, so your desk is never left in game mode.",
    points: ["Resolution + refresh", "Scaling + layout", "Per-monitor"],
  },
  {
    title: "Hotkeys",
    body: "Global shortcuts work from anywhere, even fullscreen. Sleep your screens, restore state, or jump to a profile without touching the mouse.",
    points: ["Works in-game", "De-duplicated", "Editable"],
  },
  {
    title: "Tray utility",
    body: "Runs quietly in the notification area. Start with Windows, switch profiles from the menu, and keep config in one readable JSON file.",
    points: ["Starts minimized", "JSON config", "No account"],
  },
];

export function Features() {
  return (
    <section
      id="features"
      className="wrap"
      style={{
        paddingTop: 72,
        paddingBottom: 72,
        borderTop: "1px solid var(--line)",
      }}
    >
      <h2 className="section-title">Built for the way you actually use a PC.</h2>
      <p className="section-lead">
        Three jobs, done without you thinking about them. No control panel, no
        five-click detour, no signing in to make your monitor work.
      </p>

      <div
        style={{
          display: "grid",
          gridTemplateColumns: "repeat(3, 1fr)",
          gap: 16,
          marginTop: 40,
        }}
        className="feature-grid"
      >
        {FEATURES.map((f, i) => (
          <Reveal
            as="div"
            key={f.title}
            delay={i * 60}
            className="card hover-lift"
          >
            <div style={{ padding: "22px 22px 24px", display: "grid", gap: 14 }}>
              <h3 style={{ margin: 0, fontSize: 17, fontWeight: 600 }}>
                {f.title}
              </h3>
              <p style={{ margin: 0, color: "var(--ink-2)", fontSize: 15 }}>
                {f.body}
              </p>
              <ul
                style={{
                  listStyle: "none",
                  margin: 0,
                  padding: 0,
                  display: "grid",
                  gap: 6,
                  borderTop: "1px solid var(--line)",
                  paddingTop: 14,
                }}
              >
                {f.points.map((p) => (
                  <li
                    key={p}
                    style={{
                      display: "flex",
                      alignItems: "center",
                      gap: 8,
                      fontSize: 13,
                      color: "var(--ink-2)",
                      fontFamily: "var(--font-mono)",
                    }}
                  >
                    <span
                      style={{
                        width: 5,
                        height: 5,
                        borderRadius: 999,
                        background: "var(--accent)",
                      }}
                    />
                    {p}
                  </li>
                ))}
              </ul>
            </div>
          </Reveal>
        ))}
      </div>
    </section>
  );
}
