import { Reveal } from "./Reveal";

const STEPS = [
  "Launch game",
  "ResSwitch detects app",
  "Resolution changes",
  "Refresh rate changes",
  "Game closes",
  "Desktop restored",
];

/** Vertical workflow timeline. One layout family; mono step labels, no eyebrow. */
export function Workflow() {
  return (
    <section
      id="workflow"
      className="wrap"
      style={{
        paddingTop: 72,
        paddingBottom: 72,
        borderTop: "1px solid var(--line)",
      }}
    >
      <h2 className="section-title">One launch, the whole chain moves.</h2>
      <p className="section-lead">
        No menus, no clicks. ResSwitch watches what is running and re-applies your
        setup the moment the foreground app changes.
      </p>

      <ol
        style={{
          listStyle: "none",
          margin: "40px 0 0",
          padding: 0,
          display: "grid",
          gridTemplateColumns: "repeat(3, 1fr)",
          gap: 1,
          background: "var(--line)",
          border: "1px solid var(--line)",
          borderRadius: "var(--radius-md)",
          overflow: "hidden",
        }}
        className="workflow-grid"
      >
        {STEPS.map((step, i) => (
          <Reveal as="li" key={step} delay={i * 50} className="hover-lift">
            <div style={{ background: "var(--surface)", padding: "20px 22px" }}>
              <div
                className="mono"
                style={{ color: "var(--accent-ink)", fontWeight: 500 }}
              >
                {String(i + 1).padStart(2, "0")}
              </div>
              <div style={{ marginTop: 8, fontWeight: 600, fontSize: 16 }}>
                {step}
              </div>
              {i < STEPS.length - 1 && (
                <svg
                  width="16"
                  height="16"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                  style={{ marginTop: 14, color: "var(--ink-3)" }}
                >
                  <path
                    d="M12 5v14M6 13l6 6 6-6"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="1.8"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                  />
                </svg>
              )}
            </div>
          </Reveal>
        ))}
      </ol>
    </section>
  );
}
