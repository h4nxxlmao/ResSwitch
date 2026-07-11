import { Reveal } from "./Reveal";

type Row = { task: string; manual: boolean; resswitch: boolean };

const ROWS: Row[] = [
  { task: "Open Display Settings", manual: true, resswitch: false },
  { task: "Pick the right resolution", manual: true, resswitch: false },
  { task: "Change refresh rate", manual: true, resswitch: false },
  { task: "Adjust scaling per app", manual: true, resswitch: false },
  { task: "Remember it next time", manual: true, resswitch: false },
  { task: "Revert when you close the app", manual: true, resswitch: false },
  { task: "Done without lifting the mouse", manual: false, resswitch: true },
];

function Mark({ on }: { on: boolean }) {
  return on ? (
    <span
      aria-label="Yes"
      style={{ display: "inline-flex", color: "var(--ok)" }}
    >
      <svg width="18" height="18" viewBox="0 0 24 24" aria-hidden="true">
        <path
          d="M5 13l4 4L19 7"
          fill="none"
          stroke="currentColor"
          strokeWidth="2.2"
          strokeLinecap="round"
          strokeLinejoin="round"
        />
      </svg>
    </span>
  ) : (
    <span
      aria-label="No"
      style={{ display: "inline-flex", color: "var(--ink-3)" }}
    >
      <svg width="18" height="18" viewBox="0 0 24 24" aria-hidden="true">
        <path
          d="M6 6l12 12M18 6L6 18"
          fill="none"
          stroke="currentColor"
          strokeWidth="2.2"
          strokeLinecap="round"
        />
      </svg>
    </span>
  );
}

export function Comparison() {
  return (
    <section
      id="compare"
      className="wrap"
      style={{
        paddingTop: 72,
        paddingBottom: 72,
        borderTop: "1px solid var(--line)",
      }}
    >
      <h2 className="section-title">Manual Settings versus ResSwitch.</h2>
      <p className="section-lead">
        Six steps you repeat by hand, every single time. ResSwitch collapses them to
        one launch.
      </p>

      <Reveal className="card" delay={40}>
        <div style={{ overflowX: "auto" }}>
          <table
            style={{
              width: "100%",
              borderCollapse: "collapse",
              fontSize: 15,
              minWidth: 420,
            }}
          >
            <thead>
              <tr style={{ background: "var(--surface-2)" }}>
                <th
                  style={{
                    textAlign: "start",
                    padding: "12px 18px",
                    fontWeight: 600,
                    fontSize: 13,
                    color: "var(--ink-2)",
                  }}
                >
                  Task
                </th>
                <th
                  style={{
                    textAlign: "center",
                    padding: "12px 18px",
                    fontWeight: 600,
                    fontSize: 13,
                    color: "var(--ink-2)",
                    width: 120,
                  }}
                >
                  Manual
                </th>
                <th
                  style={{
                    textAlign: "center",
                    padding: "12px 18px",
                    fontWeight: 600,
                    fontSize: 13,
                    color: "var(--accent-ink)",
                    width: 120,
                  }}
                >
                  ResSwitch
                </th>
              </tr>
            </thead>
            <tbody>
              {ROWS.map((r, i) => (
                <tr
                  key={r.task}
                  style={{
                    borderTop: "1px solid var(--line)",
                    background: i === ROWS.length - 1 ? "var(--accent-wash)" : "var(--surface)",
                  }}
                >
                  <td style={{ padding: "12px 18px" }}>{r.task}</td>
                  <td style={{ padding: "12px 18px", textAlign: "center" }}>
                    <Mark on={r.manual} />
                  </td>
                  <td style={{ padding: "12px 18px", textAlign: "center" }}>
                    <Mark on={r.resswitch} />
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </Reveal>
    </section>
  );
}
