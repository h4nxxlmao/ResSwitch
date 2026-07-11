import { Reveal } from "./Reveal";

type Shortcut = { keys: string[]; action: string };

const SHORTCUTS: Shortcut[] = [
  { keys: ["F9"], action: "Switch to Native 144" },
  { keys: ["F10"], action: "Switch to Stretched 144" },
  { keys: ["Ctrl", "Alt", "R"], action: "Open ResSwitch" },
  { keys: ["Ctrl", "Alt", "S"], action: "Sleep screens" },
  { keys: ["Ctrl", "Alt", "B"], action: "Restore previous state" },
  { keys: ["Ctrl", "Alt", "1"], action: "Built-in display only" },
];

export function Shortcuts() {
  return (
    <section
      id="shortcuts"
      className="wrap"
      style={{
        paddingTop: 72,
        paddingBottom: 72,
        borderTop: "1px solid var(--line)",
      }}
    >
      <h2 className="section-title">Every action, one keystroke.</h2>
      <p className="section-lead">
        Defaults out of the box. Change any of them in the Startup tab, duplications
        are removed before they register.
      </p>

      <div
        style={{
          display: "grid",
          gridTemplateColumns: "repeat(3, 1fr)",
          gap: 12,
          marginTop: 40,
        }}
        className="shortcut-grid"
      >
        {SHORTCUTS.map((s, i) => (
          <Reveal as="div" key={s.action} delay={(i % 3) * 40} className="card hover-lift">
            <div
              style={{
                padding: "16px 18px",
                display: "flex",
                alignItems: "center",
                justifyContent: "space-between",
                gap: 12,
              }}
            >
              <span style={{ display: "inline-flex", gap: 4, flexWrap: "wrap" }}>
                {s.keys.map((k) => (
                  <kbd key={k} className="keycap">
                    {k}
                  </kbd>
                ))}
              </span>
              <span style={{ fontSize: 14, color: "var(--ink-2)", textAlign: "end" }}>
                {s.action}
              </span>
            </div>
          </Reveal>
        ))}
      </div>
    </section>
  );
}
