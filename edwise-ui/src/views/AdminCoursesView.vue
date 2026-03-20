<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AlertBanner from '../components/AlertBanner.vue'
import CourseTable from '../components/CourseTable.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import * as courseService from '../services/courseService'

const router = useRouter()
const loading = ref(false)
const courses = ref([])
const errorMessage = ref('')
const successMessage = ref('')

async function loadCourses() {
  loading.value = true
  errorMessage.value = ''
  try {
    const response = await courseService.getAll()
    courses.value = response.data
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not load courses.'
  } finally {
    loading.value = false
  }
}

function goToCreate() {
  router.push('/admin/courses/new')
}

function handleEdit(course) {
  router.push(`/admin/courses/${course.courseId}/edit`)
}

function handleViewStudents(course) {
  router.push(`/admin/courses/${course.courseId}`)
}

async function handleDelete(course) {
  if (!window.confirm(`Delete course "${course.title}"?`)) return

  errorMessage.value = ''
  successMessage.value = ''
  try {
    await courseService.remove(course.courseId)
    courses.value = courses.value.filter((item) => item.courseId !== course.courseId)
    successMessage.value = 'Course deleted successfully.'
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not delete course.'
  }
}

onMounted(() => {
  loadCourses()
})
</script>

<template>
  <section class="page">
    <h1>Admin Courses</h1>
    <button type="button" @click="goToCreate">Create Course</button>

    <AlertBanner :message="errorMessage" />
    <AlertBanner :message="successMessage" type="success" />
    <LoadingSpinner v-if="loading" />
    <CourseTable
      v-else
      :courses="courses"
      @view-students="handleViewStudents"
      @edit="handleEdit"
      @delete="handleDelete"
    />
  </section>
</template>
