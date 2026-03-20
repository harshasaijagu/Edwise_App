<script setup>
import { reactive, ref } from 'vue'
import { useRouter } from 'vue-router'
import AlertBanner from '../components/AlertBanner.vue'
import { useAuthStore } from '../stores/authStore'

const authStore = useAuthStore()
const router = useRouter()

const form = reactive({
  email: '',
  password: '',
  confirmPassword: ''
})

const loading = ref(false)
const errorMessage = ref('')
const successMessage = ref('')

async function handleSubmit() {
  errorMessage.value = ''
  successMessage.value = ''

  if (form.password !== form.confirmPassword) {
    errorMessage.value = 'Password and confirm password must match.'
    return
  }

  loading.value = true
  try {
    await authStore.register({
      email: form.email,
      password: form.password
    })
    successMessage.value = 'Registration successful. Please login.'
    setTimeout(() => {
      router.push('/login')
    }, 700)
  } catch (error) {
    const apiError = error?.response?.data
    errorMessage.value = apiError?.message || 'Registration failed. Please verify inputs.'
  } finally {
    loading.value = false
  }
}
</script>

<template>
  <section class="page">
    <h1>Register</h1>
    <AlertBanner :message="errorMessage" />
    <AlertBanner :message="successMessage" type="success" />
    <form class="form-grid" @submit.prevent="handleSubmit">
      <div>
        <label for="email">Email</label>
        <input id="email" v-model="form.email" type="email" required />
      </div>
      <div>
        <label for="password">Password</label>
        <input id="password" v-model="form.password" type="password" required />
      </div>
      <div>
        <label for="confirmPassword">Confirm Password</label>
        <input id="confirmPassword" v-model="form.confirmPassword" type="password" required />
      </div>
      <button type="submit" :disabled="loading">{{ loading ? 'Creating account...' : 'Register' }}</button>
    </form>
  </section>
</template>
