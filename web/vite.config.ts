import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    // During development, the React app (port 5173) forwards /api calls to the .NET Api (port 5024).
    // The browser sees one origin, so no CORS setup is needed.
    proxy: {
      '/api': 'http://localhost:5024',
    },
  },
})