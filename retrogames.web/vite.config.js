import { defineConfig } from 'vite'
import react from '@vitejs/plugin-react'

// O servidor de desenvolvimento repassa /api para a API (porta 5080).
// Para o navegador, front-end e API têm a mesma origem: sem CORS e com cookie SameSite=Strict.
export default defineConfig({
  plugins: [react()],
  server: {
    port: 5173,
    proxy: {
      '/api': {
        target: 'http://localhost:5080',
        changeOrigin: false,
      },
    },
  },
})
