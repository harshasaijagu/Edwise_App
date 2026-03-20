<script setup>
import { onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AlertBanner from '../components/AlertBanner.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import * as enrollmentService from '../services/enrollmentService'

const router = useRouter()
const courses = ref([])
const loading = ref(false)
const errorMessage = ref('')
const successMessage = ref('')
const statusFilter = ref('active')

async function loadMyCourses() {
  loading.value = true
  errorMessage.value = ''
  try {
    const response = await enrollmentService.myCourses(statusFilter.value)
    courses.value = response.data
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not load your enrolled courses.'
  } finally {
    loading.value = false
  }
}

async function handleUnenroll(course) {
  if (course.status !== 'Active') return

  errorMessage.value = ''
  successMessage.value = ''
  try {
    await enrollmentService.unenroll(course.courseOfferingId)
    courses.value = courses.value.filter((item) => item.enrollmentId !== course.enrollmentId)
    successMessage.value = `Unenrolled from ${course.title} (${course.term} ${course.year}).`
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not unenroll from this course.'
  }
}

onMounted(() => {
  loadMyCourses()
})
</script>

<template>
  <section class="page">
    <h1>My Courses</h1>
    <div class="actions">
      <label for="statusFilter">Filter</label>
      <select id="statusFilter" v-model="statusFilter" @change="loadMyCourses">
        <option value="active">Active</option>
        <option value="completed">Completed</option>
        <option value="all">All</option>
      </select>
    </div>
    <AlertBanner :message="errorMessage" />
    <AlertBanner :message="successMessage" type="success" />

    <LoadingSpinner v-if="loading" />
    <p v-else-if="courses.length === 0">
      You are not enrolled in any courses yet.
      <RouterLink to="/courses">Browse courses</RouterLink>
    </p>
    <div v-else class="course-grid">
      <article v-for="course in courses" :key="course.enrollmentId" class="course-card">
        <h3>{{ course.title }}</h3>
        <p>{{ course.description }}</p>
        <p><strong>Offering:</strong> {{ course.term }} {{ course.year }}</p>
        <p><strong>Status:</strong> {{ course.status }}</p>
        <small>
          {{ new Date(course.startsOn).toLocaleDateString() }} - {{ new Date(course.endsOn).toLocaleDateString() }}
        </small>
        <br />
        <small>Enrolled: {{ new Date(course.enrolledAt).toLocaleString() }}</small>
        <small v-if="course.completedAt"><br />Completed: {{ new Date(course.completedAt).toLocaleString() }}</small>
        <small>Created: {{ new Date(course.createdAt).toLocaleString() }}</small>
        <div class="course-actions">
          <button type="button" @click="router.push(`/courses/${course.courseId}`)">View Details</button>
          <button v-if="course.status === 'Active'" type="button" @click="handleUnenroll(course)">
            Unenroll
          </button>
        </div>
      </article>
    </div>
  </section>
</template>
