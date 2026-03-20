<script setup>
import { computed } from 'vue'
import { useAuthStore } from '../stores/authStore'

const authStore = useAuthStore()

const isLoggedIn = computed(() => authStore.isAuthenticated)
const isAdmin = computed(() => authStore.isAdmin)
const userEmail = computed(() => authStore.user?.email || '')

function handleLogout() {
  authStore.logout()
}
</script>

<template>
  <header class="navbar">
    <div class="navbar-inner">
      <RouterLink class="brand" to="/">EdWise</RouterLink>

      <nav class="nav-links">
        <RouterLink to="/">Home</RouterLink>
        <RouterLink to="/courses">Courses</RouterLink>
        <RouterLink v-if="isLoggedIn && !isAdmin" to="/my-courses">My Courses</RouterLink>
        <RouterLink v-if="isAdmin" to="/admin/courses">Admin Courses</RouterLink>
      </nav>

      <div class="auth-actions">
        <span v-if="isLoggedIn" class="user-email">{{ userEmail }}</span>
        <RouterLink v-if="!isLoggedIn" to="/login">Login</RouterLink> 
        <RouterLink v-if="!isLoggedIn" to="/register">Register</RouterLink>
        <button v-if="isLoggedIn" type="button" @click="handleLogout">Logout</button>
      </div>
    </div>
  </header>
</template>
