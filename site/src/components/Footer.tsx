export function Footer() {
  return (
    <footer
      style={{
        borderTop: "1px solid var(--line)",
        background: "var(--surface-2)",
      }}
    >
      <div
        className="wrap"
        style={{
          paddingTop: 48,
          paddingBottom: 32,
          display: "grid",
          gridTemplateColumns: "1fr auto",
          gap: 24,
          alignItems: "center",
        }}
      >
        <div style={{ display: "flex", alignItems: "center", gap: 9 }}>
          <svg viewBox="0 0 24 24" width="20" height="20" aria-hidden="true">
            <rect x="3" y="4" width="18" height="12" rx="2" fill="none" stroke="var(--accent)" strokeWidth="1.7" />
            <path d="M9 20h6" stroke="var(--accent)" strokeWidth="1.7" strokeLinecap="round" />
            <circle cx="12" cy="10" r="2.1" fill="var(--accent)" />
          </svg>
          <span style={{ fontWeight: 700, letterSpacing: "-0.01em" }}>ResSwitch</span>
        </div>

        <nav
          aria-label="Footer"
          style={{
            display: "flex",
            flexWrap: "wrap",
            gap: 20,
            fontSize: 14,
            color: "var(--ink-2)",
          }}
        >
          <a href="https://github.com/h4nxxlmao/ResSwitch">GitHub</a>
          <a href="https://github.com/h4nxxlmao/ResSwitch/releases">Latest release</a>
          <a href="https://github.com/h4nxxlmao/ResSwitch/blob/main/LICENSE">MIT License</a>
          <span className="mono" style={{ color: "var(--ink-3)" }}>
            .NET 8 · C#
          </span>
        </nav>
      </div>

      <div
        className="wrap"
        style={{
          paddingBottom: 40,
          display: "flex",
          flexWrap: "wrap",
          gap: 12,
          alignItems: "center",
          borderTop: "1px solid var(--line)",
          paddingTop: 20,
        }}
      >
        <span className="mono" style={{ color: "var(--ink-3)", fontSize: 11 }}>
          Built by one person who got tired of opening Display Settings.
        </span>
        <span className="mono" style={{ color: "var(--ink-3)", fontSize: 11, marginInlineStart: "auto" }}>
          no ads · no telemetry · no account
        </span>
      </div>
    </footer>
  );
}
