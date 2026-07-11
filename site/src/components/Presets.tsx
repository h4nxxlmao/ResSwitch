import { Reveal } from "./Reveal";

type Preset = {
  app: string;
  glyph: string;
  res: string;
  hz: string;
  scale: string;
  trigger: string;
};

const PRESETS: Preset[] = [
  { app: "Valorant", glyph: "V", res: "1920 × 1080", hz: "144 Hz", scale: "100%", trigger: "On launch" },
  { app: "CS2", glyph: "C", res: "1280 × 960", hz: "144 Hz", scale: "100%", trigger: "On launch" },
  { app: "VS Code", glyph: "VS", res: "2560 × 1440", hz: "120 Hz", scale: "125%", trigger: "On focus" },
  { app: "OBS", glyph: "O", res: "1920 × 1080", hz: "60 Hz", scale: "100%", trigger: "On launch" },
  { app: "Desktop", glyph: "D", res: "2560 × 1440", hz: "120 Hz", scale: "125%", trigger: "Default" },
];

const FIELDS: { key: keyof Preset; label: string }[] = [
  { key: "res", label: "Resolution" },
  { key: "hz", label: "Refresh rate" },
  { key: "scale", label: "Scaling" },
  { key: "trigger", label: "Trigger" },
];

export function Presets() {
  return (
    <section
      id="presets"
      className="wrap"
      style={{
        paddingTop: 72,
        paddingBottom: 72,
        borderTop: "1px solid var(--line)",
      }}
    >
      <h2 className="section-title">Presets you would actually set.</h2>
      <p className="section-lead">
        Bind a display state to the apps you use. These are pulled from a real
        two-monitor Windows rig — stretched CS at 144 Hz, sharp 1440p in the editor.
      </p>

      <div
        style={{
          display: "grid",
          gridTemplateColumns: "repeat(auto-fill, minmax(220px, 1fr))",
          gap: 16,
          marginTop: 40,
        }}
        className="preset-grid"
      >
        {PRESETS.map((p, i) => (
          <Reveal as="div" key={p.app} delay={(i % 3) * 50} className="card hover-lift">
            <div style={{ padding: 18 }}>
              <div style={{ display: "flex", alignItems: "center", gap: 10 }}>
                <span
                  aria-hidden="true"
                  style={{
                    width: 34,
                    height: 34,
                    borderRadius: 8,
                    display: "inline-flex",
                    alignItems: "center",
                    justifyContent: "center",
                    background: "var(--accent-wash)",
                    border: "1px solid var(--accent)",
                    color: "var(--accent-ink)",
                    fontWeight: 700,
                    fontSize: 14,
                  }}
                >
                  {p.glyph}
                </span>
                <span style={{ fontWeight: 600, fontSize: 15 }}>{p.app}</span>
              </div>

              <dl style={{ margin: "16px 0 0", display: "grid", gap: 0 }}>
                {FIELDS.map((f) => (
                  <div
                    key={f.key}
                    style={{
                      display: "flex",
                      justifyContent: "space-between",
                      alignItems: "baseline",
                      gap: 12,
                      padding: "8px 0",
                      borderTop: "1px solid var(--line)",
                    }}
                  >
                    <dt
                      className="mono"
                      style={{ color: "var(--ink-3)", fontSize: 11 }}
                    >
                      {f.label}
                    </dt>
                    <dd
                      className="mono"
                      style={{
                        margin: 0,
                        color: "var(--ink)",
                        fontSize: 13,
                        fontWeight: 500,
                      }}
                    >
                      {p[f.key]}
                    </dd>
                  </div>
                ))}
              </dl>
            </div>
          </Reveal>
        ))}
      </div>
    </section>
  );
}
