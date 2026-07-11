import { defineConfig } from "vite";
import react from "@vitejs/plugin-react";
import tailwindcss from "@tailwindcss/vite";

export default defineConfig({
  base: "/ResSwitch/",
  root: ".",
  plugins: [react(), tailwindcss()],
});
