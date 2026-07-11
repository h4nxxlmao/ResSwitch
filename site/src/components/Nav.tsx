export function Nav() {
  return (
    <header
      style={{
        position: "sticky",
        top: 0,
        zIndex: 50,
        background: "var(--bg)",
        borderBottom: "1px solid var(--line-strong)",
      }}
    >
      <div
        className="wrap"
        style={{
          height: 64,
          display: "flex",
          alignItems: "center",
          gap: 24,
        }}
      >
        <a
          href="#top"
          style={{ display: "inline-flex", alignItems: "center", gap: 9, textDecoration: "none", fontWeight: 700, letterSpacing: "-0.01em" }}
        >
          <svg viewBox="0 0 24 24" width="22" height="22" aria-hidden="true">
            <rect x="3" y="4" width="18" height="12" rx="2" fill="none" stroke="var(--accent)" strokeWidth="1.7" />
            <path d="M9 20h6" stroke="var(--accent)" strokeWidth="1.7" strokeLinecap="round" />
            <circle cx="12" cy="10" r="2.1" fill="var(--accent)" />
          </svg>
          <span style={{ fontSize: 18 }}>ResSwitch</span>
        </a>

        <nav
          aria-label="Primary"
          style={{
            display: "flex",
            gap: 22,
            marginInlineStart: "auto",
            fontSize: 15,
            fontWeight: 500,
            color: "var(--ink-2)",
          }}
          className="nav-links"
        >
          <a href="#workflow">How it works</a>
          <a href="#presets">Presets</a>
          <a href="#shortcuts">Shortcuts</a>
          <a href="#faq">FAQ</a>
        </nav>

        <a
          className="btn btn-primary"
          href="https://github.com/h4nxxlmao/ResSwitch/releases"
          style={{ height: 40, fontSize: 14 }}
        >
          Download
        </a>
      </div>
    </header>
  );
}
