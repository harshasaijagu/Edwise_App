<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AlertBanner from '../components/AlertBanner.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import * as courseService from '../services/courseService'
import * as enrollmentService from '../services/enrollmentService'
import { useAuthStore } from '../stores/authStore'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const loading = ref(false)
const course = ref(null)
const enrolledOfferingIds = ref(new Set())
const errorMessage = ref('')
const successMessage = ref('')

const canManageEnrollment = computed(() => authStore.isAuthenticated && !authStore.isAdmin)

async function loadCourse() {
  loading.value = true
  errorMessage.value = ''
  const id = Number(route.params.id)
  try {
    const response = await courseService.getById(id)
    course.value = response.data

    if (canManageEnrollment.value) {
      const myCoursesResponse = await enrollmentService.myCourses('active')
      enrolledOfferingIds.value = new Set(myCoursesResponse.data.map((item) => item.courseOfferingId))
    }
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not load course details.'
  } finally {
    loading.value = false
  }
}

function isOfferingEnrolled(courseOfferingId) {
  return enrolledOfferingIds.value.has(courseOfferingId)
}

async function handleEnrollmentToggle(offering) {
  errorMessage.value = ''
  successMessage.value = ''
  try {
    if (isOfferingEnrolled(offering.courseOfferingId)) {
      await enrollmentService.unenroll(offering.courseOfferingId)
      enrolledOfferingIds.value.delete(offering.courseOfferingId)
      successMessage.value = `You have been unenrolled from ${offering.term} ${offering.year}.`
    } else {
      await enrollmentService.enroll(offering.courseOfferingId)
      enrolledOfferingIds.value.add(offering.courseOfferingId)
      successMessage.value = `You are now enrolled in ${offering.term} ${offering.year}.`
    }
    await loadCourse()
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Enrollment action failed.'
  }
}

onMounted(() => {
  loadCourse()
})
</script>

<template>
  <section class="page">
    <button type="button" @click="router.push('/courses')">Back to Courses</button>
    <AlertBanner :message="errorMessage" />
    <AlertBanner :message="successMessage" type="success" />
    <LoadingSpinner v-if="loading" />

    <div v-else-if="course">
      <h1>{{ course.title }}</h1>
      <p>{{ course.description }}</p>
      <p><strong>Created:</strong> {{ new Date(course.createdAt).toLocaleString() }}</p>

      <h2>Offerings</h2>
      <p v-if="!course.offerings?.length">No offerings published yet.</p>
      <table v-else class="course-table">
        <thead>
          <tr>
            <th>Term</th>
            <th>Dates</th>
            <th>Seats</th>
            <th>Status</th>
            <th v-if="canManageEnrollment">Action</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="offering in course.offerings" :key="offering.courseOfferingId">
            <td>{{ offering.term }} {{ offering.year }}</td>
            <td>
              {{ new Date(offering.startsOn).toLocaleDateString() }} -
              {{ new Date(offering.endsOn).toLocaleDateString() }}
            </td>
            <td>{{ offering.activeEnrollmentCount }}/{{ offering.capacity }} ({{ offering.seatsLeft }} left)</td>
            <td>{{ offering.isEnrollmentOpen ? 'Open' : 'Closed' }}</td>
            <td v-if="canManageEnrollment">
              <button
                type="button"
                :disabled="(!isOfferingEnrolled(offering.courseOfferingId) && offering.seatsLeft <= 0) || !offering.isEnrollmentOpen"
                @click="handleEnrollmentToggle(offering)"
              >
                {{
                  !offering.isEnrollmentOpen
                    ? 'Closed'
                    : isOfferingEnrolled(offering.courseOfferingId)
                      ? 'Unenroll'
                      : offering.seatsLeft <= 0
                        ? 'Class Full'
                        : 'Enroll'
                }}
              </button>
            </td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>
