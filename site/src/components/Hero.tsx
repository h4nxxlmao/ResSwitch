import { AppPreview } from "./AppPreview";

const META = ["Windows 10 / 11", ".NET 8", "~4 MB", "Open Source"];

export function Hero() {
  return (
    <section
      id="top"
      className="wrap hero-split"
      style={{
        gap: 56,
        alignItems: "center",
        paddingTop: 72,
        paddingBottom: 80,
      }}
    >
      <div>
        <h1
          style={{
            margin: 0,
            fontSize: "clamp(34px, 5vw, 54px)",
            lineHeight: 1.05,
            letterSpacing: "-0.03em",
            fontWeight: 700,
          }}
        >
          Your display switches itself.
        </h1>
        <p
          style={{
            margin: "20px 0 0",
            fontSize: 18,
            color: "var(--ink-2)",
            maxWidth: "44ch",
          }}
        >
          Launch a game and the monitor is already right. Close it and your desktop
          comes back — same as you left it, no control panel, no five clicks.
        </p>

        <div style={{ display: "flex", gap: 12, marginTop: 28, flexWrap: "wrap" }}>
          <a
            className="btn btn-primary hero-cta"
            href="https://github.com/h4nxxlmao/ResSwitch/releases"
          >
            Download
          </a>
          <a
            className="btn btn-ghost hero-cta"
            href="https://github.com/h4nxxlmao/ResSwitch"
          >
            GitHub
          </a>
        </div>

        <ul
          style={{
            listStyle: "none",
            display: "flex",
            flexWrap: "wrap",
            gap: 8,
            margin: "28px 0 0",
            padding: 0,
          }}
        >
          {META.map((m) => (
            <li
              key={m}
              className="mono"
              style={{
                padding: "5px 10px",
                borderRadius: 999,
                background: "var(--surface-2)",
                border: "1px solid var(--line)",
                color: "var(--ink-2)",
                fontSize: 11,
              }}
            >
              {m}
            </li>
          ))}
        </ul>
      </div>

      <AppPreview />
    </section>
  );
}
