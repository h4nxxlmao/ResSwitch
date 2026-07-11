"use client";
import { useState } from "react";

type QA = { q: string; a: string };

const FAQS: QA[] = [
  {
    q: "Does it work on Windows 10?",
    a: "Yes. ResSwitch runs on Windows 10 and Windows 11 with the .NET 8 Desktop Runtime. It uses the Windows display API, so behaviour matches what you see in Settings.",
  },
  {
    q: "Will it change my desktop while I am working?",
    a: "Only when a profile tells it to. A profile can trigger on app launch, on window focus, or never. Your Desktop preset is the default that everything reverts to.",
  },
  {
    q: "Why does monitor enable or disable ask for admin?",
    a: "Toggling a monitor device uses Windows PnP commands that need elevation. ResSwitch shows the UAC prompt and only proceeds if you allow it. If you cancel, nothing changes.",
  },
  {
    q: "Is my config sent anywhere?",
    a: "No. ResSwitch stores everything in a local JSON file at %APPDATA%\\ResSwitch\\config.json. There is no account, no telemetry, and no network connection.",
  },
  {
    q: "Can I use my own hotkeys?",
    a: "Yes. Every shortcut is editable in the Startup tab. Duplicate combinations are removed before they are registered, so two profiles never fight over the same key.",
  },
];

export function FAQ() {
  const [open, setOpen] = useState<number | null>(0);

  return (
    <section
      id="faq"
      className="wrap"
      style={{
        paddingTop: 72,
        paddingBottom: 72,
        borderTop: "1px solid var(--line)",
      }}
    >
      <h2 className="section-title">Questions, answered plainly.</h2>
      <p className="section-lead">
        The things people ask before they install a tool that touches their
        monitors.
      </p>

      <div style={{ marginTop: 36, maxWidth: 760, display: "grid", gap: 10 }}>
        {FAQS.map((item, i) => {
          const isOpen = open === i;
          return (
            <div key={item.q} className="card" style={{ overflow: "hidden" }}>
              <button
                type="button"
                onClick={() => setOpen(isOpen ? null : i)}
                aria-expanded={isOpen}
                style={{
                  width: "100%",
                  display: "flex",
                  alignItems: "center",
                  justifyContent: "space-between",
                  gap: 16,
                  padding: "18px 20px",
                  background: "transparent",
                  border: "none",
                  cursor: "pointer",
                  fontFamily: "inherit",
                  fontSize: 16,
                  fontWeight: 600,
                  color: "var(--ink)",
                  textAlign: "start",
                }}
              >
                {item.q}
                <svg
                  width="18"
                  height="18"
                  viewBox="0 0 24 24"
                  aria-hidden="true"
                  style={{
                    flexShrink: 0,
                    color: "var(--accent-ink)",
                    transform: isOpen ? "rotate(180deg)" : "none",
                    transition: "transform 150ms ease",
                  }}
                >
                  <path
                    d="M6 9l6 6 6-6"
                    fill="none"
                    stroke="currentColor"
                    strokeWidth="2"
                    strokeLinecap="round"
                    strokeLinejoin="round"
                  />
                </svg>
              </button>
              {isOpen && (
                <div
                  style={{
                    padding: "0 20px 18px",
                    color: "var(--ink-2)",
                    fontSize: 15,
                    maxWidth: "64ch",
                  }}
                >
                  {item.a}
                </div>
              )}
            </div>
          );
        })}
      </div>
    </section>
  );
}
