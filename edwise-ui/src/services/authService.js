import apiClient from './apiClient'

export function register(payload) {
  return apiClient.post('/api/auth/register', payload)
}

export function login(payload) {
  return apiClient.post('/api/auth/login', payload)
}

export function me() {
  return apiClient.get('/api/auth/me')
}
