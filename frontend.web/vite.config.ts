import react from "@vitejs/plugin-react";
import { defineConfig } from "vite";

export default defineConfig({
  // Run Vite DevTools during development without adding them to production builds.
  devtools: {
    apply: "serve",
  },
  plugins: [react()],

  server: {
    proxy: {
      // Forward browser API calls to ASP.NET so local development needs no CORS setup.
      "/api": {
        target: "http://localhost:5000",
        changeOrigin: true,
      },
    },
  },
});
