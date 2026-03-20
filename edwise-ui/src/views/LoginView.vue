<script setup>
import { reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AlertBanner from '../components/AlertBanner.vue'
import { useAuthStore } from '../stores/authStore'

const authStore = useAuthStore()
const route = useRoute()
const router = useRouter()

const form = reactive({
  email: '',
  password: ''
})

const loading = ref(false)
const errorMessage = ref('')

async function handleSubmit() {
  errorMessage.value = ''
  loading.value = true
  try {
    await authStore.login(form)
    const redirectPath = route.query.redirect || '/courses'
    router.push(redirectPath)
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Login failed. Check credentials and try again.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <section class="page">
    <h1>Login</h1>
    <AlertBanner :message="errorMessage" />
    <form class="form-grid" @submit.prevent="handleSubmit">
      <div>
        <label for="email">Email</label>
        <input id="email" v-model="form.email" type="email" required />
      </div>
      <div>
        <label for="password">Password</label>
        <input id="password" v-model="form.password" type="password" required />
      </div>
      <button type="submit" :disabled="loading">{{ loading ? 'Logging in...' : 'Login' }}</button>
    </form>
  </section>
</template>
