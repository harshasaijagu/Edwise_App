<script setup>
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AlertBanner from '../components/AlertBanner.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import * as courseService from '../services/courseService'

const route = useRoute()
const router = useRouter()
const loading = ref(false)
const saving = ref(false)
const errorMessage = ref('')
const successMessage = ref('')

const form = reactive({
  title: '',
  description: ''
})

const courseId = computed(() => Number(route.params.id))
const isEditMode = computed(() => Number.isFinite(courseId.value) && courseId.value > 0)

async function loadCourse() {
  if (!isEditMode.value) return

  loading.value = true
  errorMessage.value = ''
  try {
    const response = await courseService.getById(courseId.value)
    form.title = response.data.title
    form.description = response.data.description
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not load the course.'
  } finally {
    loading.value = false
  }
}

async function handleSubmit() {
  errorMessage.value = ''
  successMessage.value = ''
  saving.value = true
  const payload = {
    title: form.title,
    description: form.description
  }

  try {
    if (isEditMode.value) {
      await courseService.update(courseId.value, payload)
      successMessage.value = 'Course updated successfully.'
    } else {
      await courseService.create(payload)
      successMessage.value = 'Course created successfully.'
    }
    setTimeout(() => {
      router.push('/admin/courses')
    }, 500)
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not save course.'
  } finally {
    saving.value = false
  }
}

onMounted(() => {
  loadCourse()
})
</script>

<template>
  <section class="page">
    <h1>{{ isEditMode ? 'Edit Course' : 'Create Course' }}</h1>
    <AlertBanner :message="errorMessage" />
    <AlertBanner :message="successMessage" type="success" />
    <LoadingSpinner v-if="loading" />

    <form v-else class="form-grid" @submit.prevent="handleSubmit">
      <div>
        <label for="title">Title</label>
        <input id="title" v-model="form.title" required />
      </div>
      <div>
        <label for="description">Description</label>
        <textarea id="description" v-model="form.description" rows="5" required />
      </div>
      <div class="actions">
        <button type="submit" :disabled="saving">{{ saving ? 'Saving...' : 'Save Course' }}</button>
        <button type="button" @click="router.push('/admin/courses')">Cancel</button>
      </div>
    </form>
  </section>
</template>
