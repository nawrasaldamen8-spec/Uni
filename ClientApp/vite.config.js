import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

function aspxSpaFallback() {
  const rewrite = (req, _res, next) => {
    const path = req.url?.split('?')[0] ?? ''
    if (!path.startsWith('/api') && /\.aspx$/i.test(path)) {
      req.url = '/index.html'
    }
    next()
  }
  return {
    name: 'aspx-spa-fallback',
    configureServer: (server) => {
      server.middlewares.use(rewrite)
    },
    configurePreviewServer: (server) => {
      server.middlewares.use(rewrite)
    },
  }
}

// https://vite.dev/config/
export default defineConfig({
  plugins: [react(), aspxSpaFallback()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5087',
        changeOrigin: true,
      },
    },
  },
})
