const CREDO = [
  { label: "MIT licensed", sub: "do what you want with it" },
  { label: "No account", sub: "ever" },
  { label: "Zero telemetry", sub: "no network calls" },
  { label: "Local config", sub: "one JSON file" },
  { label: "4 MB on disk", sub: "runs from the tray" },
];

/** Honest open-source credibility strip. Real facts only — no invented stats. */
export function Credo() {
  return (
    <section
      className="wrap"
      style={{
        paddingTop: 28,
        paddingBottom: 28,
        borderTop: "1px solid var(--line)",
        borderBottom: "1px solid var(--line)",
        background: "var(--surface)",
      }}
    >
      <ul
        style={{
          listStyle: "none",
          margin: 0,
          padding: 0,
          display: "grid",
          gridTemplateColumns: "repeat(5, 1fr)",
          gap: 1,
          background: "var(--line)",
          borderRadius: "var(--radius-md)",
          overflow: "hidden",
        }}
        className="credo-grid"
      >
        {CREDO.map((c) => (
          <li key={c.label} style={{ background: "var(--surface)", padding: "14px 16px" }}>
            <div style={{ display: "flex", alignItems: "center", gap: 8 }}>
              <span
                style={{
                  width: 6,
                  height: 6,
                  borderRadius: 999,
                  background: "var(--accent)",
                  flexShrink: 0,
                }}
              />
              <span style={{ fontWeight: 600, fontSize: 14, letterSpacing: "-0.01em" }}>
                {c.label}
              </span>
            </div>
            <div className="mono" style={{ marginTop: 4, color: "var(--ink-3)", fontSize: 11 }}>
              {c.sub}
            </div>
          </li>
        ))}
      </ul>
    </section>
  );
}
