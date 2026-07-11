import { Nav } from "./components/Nav";
import { Hero } from "./components/Hero";
import { Credo } from "./components/Credo";
import { Workflow } from "./components/Workflow";
import { Features } from "./components/Features";
import { Watchlist } from "./components/Watchlist";
import { Presets } from "./components/Presets";
import { Shortcuts } from "./components/Shortcuts";
import { Comparison } from "./components/Comparison";
import { FAQ } from "./components/FAQ";
import { Footer } from "./components/Footer";

export default function App() {
  return (
    <>
      <a
        href="#top"
        style={{
          position: "absolute",
          left: -999,
          top: 0,
          background: "var(--ink)",
          color: "#fff",
          padding: "8px 14px",
          borderRadius: 6,
          zIndex: 100,
        }}
        onFocus={(e) => {
          e.currentTarget.style.left = "12px";
          e.currentTarget.style.top = "12px";
        }}
        onBlur={(e) => {
          e.currentTarget.style.left = "-999px";
        }}
      >
        Skip to content
      </a>

      <Nav />
      <main>
        <Hero />
        <Credo />
        <Workflow />
        <Features />
        <Watchlist />
        <Presets />
        <Shortcuts />
        <Comparison />
        <FAQ />
      </main>
      <Footer />
    </>
  );
}
