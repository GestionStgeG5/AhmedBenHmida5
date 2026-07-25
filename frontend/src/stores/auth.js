import { defineStore } from 'pinia'
import api from '../services/api'

// NOTE SECURITE :
// localStorage est utilisé ici pour la simplicité de la démo (le token
// survit à un rafraichissement de page). Pour une sécurité renforcée en
// production, préférez un cookie HttpOnly + Secure + SameSite généré par
// le backend, qui n'est jamais accessible en JavaScript (protection contre
// le vol de token via XSS).
const TOKEN_KEY = 'auth_token'
const USER_KEY = 'auth_user'

export const useAuthStore = defineStore('auth', {
  state: () => ({
    token: localStorage.getItem(TOKEN_KEY) || null,
    user: JSON.parse(localStorage.getItem(USER_KEY) || 'null')
  }),

  getters: {
    isAuthenticated: (state) => !!state.token,
    role: (state) => state.user?.role || null
  },

  actions: {
    async login(email, password) {
      const response = await api.post('/auth/login', { email, password })
      const { token, email: userEmail, role, fullName, expiresAt } = response.data

      this.token = token
      this.user = { email: userEmail, role, fullName, expiresAt }

      localStorage.setItem(TOKEN_KEY, token)
      localStorage.setItem(USER_KEY, JSON.stringify(this.user))

      return this.user
    },

    logout() {
      this.token = null
      this.user = null
      localStorage.removeItem(TOKEN_KEY)
      localStorage.removeItem(USER_KEY)
    }
  }
})
