<script setup>
import { onMounted } from 'vue'
import Navbar from './components/Navbar.vue'
import { useAuthStore } from './stores/authStore'

const authStore = useAuthStore()

onMounted(() => {
  authStore.initialize()
})
</script>

<template>
  <Navbar />
  <main class="app-container">
    <p v-if="authStore.isLoadingUser" class="loading">Restoring session...</p>
    <RouterView />
  </main>
</template>
