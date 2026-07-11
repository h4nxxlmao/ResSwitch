"use client";
import { useEffect, useRef, useState, type ReactNode } from "react";

/**
 * Reveal-on-scroll wrapper. Uses IntersectionObserver (no scroll listeners,
 * per skill 5.D). Degrades to visible under reduced-motion or no IO support.
 */
export function Reveal({
  children,
  className = "",
  as: Tag = "div",
  delay = 0,
  style,
}: {
  children: ReactNode;
  className?: string;
  as?: "div" | "section" | "li" | "tr";
  delay?: number;
  style?: React.CSSProperties;
}): ReactNode {
  const ref = useRef<HTMLElement | null>(null);
  const [visible, setVisible] = useState(false);

  useEffect(() => {
    const el = ref.current;
    if (!el) return;
    const reduce = window.matchMedia("(prefers-reduced-motion: reduce)").matches;
    if (reduce || !("IntersectionObserver" in window)) {
      setVisible(true);
      return;
    }
    const io = new IntersectionObserver(
      (entries) => {
        entries.forEach((entry) => {
          if (entry.isIntersecting) {
            setVisible(true);
            io.unobserve(entry.target);
          }
        });
      },
      { rootMargin: "0px 0px -8% 0px", threshold: 0.12 },
    );
    io.observe(el);
    return () => io.disconnect();
  }, []);

  const base = delay ? { transitionDelay: `${delay}ms` } : undefined;
  const merged: React.CSSProperties | undefined = style
    ? { ...base, ...style }
    : base;

  const cls = `reveal ${visible ? "is-visible" : ""} ${className}`.trim();
  if (Tag === "section") {
    return (
      <section
        ref={ref as React.RefObject<HTMLElement>}
        className={cls}
        style={merged}
      >
        {children}
      </section>
    );
  }
  if (Tag === "li") {
    return (
      <li
        ref={ref as React.RefObject<HTMLLIElement>}
        className={cls}
        style={merged}
      >
        {children}
      </li>
    );
  }
  if (Tag === "tr") {
    return (
      <tr
        ref={ref as React.RefObject<HTMLTableRowElement>}
        className={cls}
        style={merged}
      >
        {children}
      </tr>
    );
  }
  return (
    <div ref={ref as React.RefObject<HTMLDivElement>} className={cls} style={merged}>
      {children}
    </div>
  );
}
