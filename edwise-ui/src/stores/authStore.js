import { computed, ref } from 'vue'
import { defineStore } from 'pinia'
import { TOKEN_KEY } from '../services/apiClient'
import * as authService from '../services/authService'

export const useAuthStore = defineStore('auth', () => {
  const token = ref(localStorage.getItem(TOKEN_KEY) || '')
  const user = ref(null)
  const isLoadingUser = ref(false)
  const initialized = ref(false)

  const isAuthenticated = computed(() => Boolean(token.value))
  const isAdmin = computed(() => {
    const roles = user.value?.roles || []
    return roles.includes('Admin')
  })

  async function initialize() {
    if (initialized.value) return
    if (!token.value) {
      initialized.value = true
      return
    }

    isLoadingUser.value = true
    try {
      const response = await authService.me()
      user.value = response.data
    } catch {
      logout()
    } finally {
      isLoadingUser.value = false
      initialized.value = true
    }
  }

  async function login(credentials) {
    const response = await authService.login(credentials)
    token.value = response.data.token
    localStorage.setItem(TOKEN_KEY, token.value)
    user.value = {
      email: response.data.email,
      roles: response.data.roles || []
    }
    initialized.value = true
    return response.data
  }

  async function register(payload) {
    return authService.register(payload)
  }

  function logout() {
    token.value = ''
    user.value = null
    localStorage.removeItem(TOKEN_KEY)
    initialized.value = true
  }

  return {
    token,
    user,
    isLoadingUser,
    isAuthenticated,
    isAdmin,
    initialize,
    login,
    register,
    logout
  }
})
