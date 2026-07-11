type ProfileRow = {
  name: string;
  res: string;
  hz: string;
  scale: string;
  active?: boolean;
};

const PROFILES: ProfileRow[] = [
  { name: "Native 144", res: "1920 × 1080", hz: "144 Hz", scale: "100%", active: true },
  { name: "Stretched 144", res: "1728 × 1080", hz: "144 Hz", scale: "100%" },
  { name: "Desktop", res: "2560 × 1440", hz: "120 Hz", scale: "125%" },
  { name: "OBS Capture", res: "1920 × 1080", hz: "60 Hz", scale: "100%" },
];

/** A faithful, real component preview of the ResSwitch window (not a fake screenshot). */
export function AppPreview() {
  return (
    <div
      className="card"
      style={{
        overflow: "hidden",
        boxShadow: "var(--shadow-md)",
        background: "var(--surface)",
      }}
      aria-label="ResSwitch application window preview"
    >
      {/* Title bar */}
      <div
        style={{
          display: "flex",
          alignItems: "center",
          gap: 8,
          padding: "10px 12px",
          borderBottom: "1px solid var(--line)",
          background: "var(--surface-2)",
        }}
      >
        <span style={{ display: "inline-flex", gap: 6 }}>
          <span style={dot("#e3a3a0")} />
          <span style={dot("#e7c79a")} />
          <span style={dot("#a8c3a0")} />
        </span>
        <span
          className="mono"
          style={{ color: "var(--ink-3)", marginInlineStart: 4 }}
        >
          ResSwitch
        </span>
        <span
          title="Active profile"
          style={{
            marginInlineStart: "auto",
            display: "inline-flex",
            alignItems: "center",
            gap: 6,
            fontFamily: "var(--font-mono)",
            fontSize: 11,
            color: "var(--ok)",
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
          Running
        </span>
      </div>

      {/* Tab strip */}
      <div
        style={{
          display: "flex",
          gap: 2,
          padding: "0 8px",
          borderBottom: "1px solid var(--line)",
          background: "var(--surface)",
        }}
      >
        {["Profiles", "Displays", "Watchlist", "Startup", "Logs"].map((t, i) => (
          <span
            key={t}
            className="mono"
            style={{
              padding: "10px 12px",
              fontSize: 12,
              fontWeight: i === 0 ? 500 : 400,
              color: i === 0 ? "var(--ink)" : "var(--ink-3)",
              borderBottom: i === 0 ? "2px solid var(--accent)" : "2px solid transparent",
              marginBottom: -1,
            }}
          >
            {t}
          </span>
        ))}
      </div>

      {/* Body */}
      <div style={{ padding: 14, display: "grid", gap: 8 }}>
        {PROFILES.map((p) => (
          <div
            key={p.name}
            style={{
              display: "flex",
              alignItems: "center",
              gap: 12,
              padding: "10px 12px",
              borderRadius: 8,
              background: p.active ? "var(--accent-wash)" : "var(--surface-2)",
              border: p.active
                ? "1px solid var(--accent)"
                : "1px solid var(--line)",
            }}
          >
            <div style={{ minWidth: 0, flex: 1 }}>
              <div
                style={{
                  display: "flex",
                  alignItems: "center",
                  gap: 8,
                  fontWeight: 600,
                  fontSize: 14,
                }}
              >
                {p.name}
                {p.active && (
                  <span
                    className="mono"
                    style={{
                      color: "var(--accent-ink)",
                      background: "var(--surface)",
                      border: "1px solid var(--accent)",
                      borderRadius: 999,
                      padding: "1px 7px",
                      fontSize: 10,
                    }}
                  >
                    ACTIVE
                  </span>
                )}
              </div>
              <div
                className="mono"
                style={{ color: "var(--ink-3)", fontSize: 11, marginTop: 2 }}
              >
                {p.res} · {p.hz} · {p.scale}
              </div>
            </div>
            <svg width="14" height="14" viewBox="0 0 24 24" aria-hidden="true">
              <path
                d="M9 18l6-6-6-6"
                fill="none"
                stroke="var(--ink-3)"
                strokeWidth="2"
                strokeLinecap="round"
                strokeLinejoin="round"
              />
            </svg>
          </div>
        ))}
      </div>

      {/* Status bar */}
      <div
        style={{
          display: "flex",
          alignItems: "center",
          gap: 12,
          padding: "8px 14px",
          borderTop: "1px solid var(--line)",
          background: "var(--surface-2)",
          fontFamily: "var(--font-mono)",
          fontSize: 11,
          color: "var(--ink-3)",
        }}
      >
        <span>2 monitors</span>
        <span>Native 144</span>
        <span style={{ marginInlineStart: "auto" }}>%APPDATA%\ResSwitch</span>
      </div>
    </div>
  );
}

function dot(color: string): React.CSSProperties {
  return {
    width: 10,
    height: 10,
    borderRadius: 999,
    background: color,
    display: "inline-block",
  };
}
