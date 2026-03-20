<script setup>
import { computed, onMounted, ref } from 'vue'
import { useRouter } from 'vue-router'
import AlertBanner from '../components/AlertBanner.vue'
import CourseCard from '../components/CourseCard.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import { useAuthStore } from '../stores/authStore'
import * as courseService from '../services/courseService'
import * as enrollmentService from '../services/enrollmentService'

const router = useRouter()
const authStore = useAuthStore()

const loading = ref(false)
const courses = ref([])
const enrolledOfferingIds = ref(new Set())
const errorMessage = ref('')
const successMessage = ref('')

const canManageEnrollment = computed(() => authStore.isAuthenticated && !authStore.isAdmin)

async function loadCourses() {
  loading.value = true
  errorMessage.value = ''
  try {
    const response = await courseService.getAll()
    courses.value = response.data

    if (canManageEnrollment.value) {
      const myCoursesResponse = await enrollmentService.myCourses('active')
      enrolledOfferingIds.value = new Set(myCoursesResponse.data.map((course) => course.courseOfferingId))
    }
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Failed to load courses.'
  } finally {
    loading.value = false
  }
}

function viewDetails(course) {
  router.push(`/courses/${course.courseId}`)
}

async function enrollOffering({ course, offering }) {
  successMessage.value = ''
  errorMessage.value = ''
  try {
    await enrollmentService.enroll(offering.courseOfferingId)
    enrolledOfferingIds.value.add(offering.courseOfferingId)
    successMessage.value = `Enrolled in ${course.title} (${offering.term} ${offering.year}).`
    await loadCourses()
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not enroll in this course.'
  }
}

async function unenrollOffering({ course, offering }) {
  successMessage.value = ''
  errorMessage.value = ''
  try {
    await enrollmentService.unenroll(offering.courseOfferingId)
    enrolledOfferingIds.value.delete(offering.courseOfferingId)
    successMessage.value = `Unenrolled from ${course.title} (${offering.term} ${offering.year}).`
    await loadCourses()
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not unenroll from this course.'
  }
}

onMounted(() => {
  loadCourses()
})
</script>

<template>
  <section class="page">
    <h1>Course Catalog</h1>
    <p v-if="canManageEnrollment">
      <RouterLink to="/my-courses">Go to My Courses</RouterLink>
    </p>

    <AlertBanner :message="errorMessage" />
    <AlertBanner :message="successMessage" type="success" />
    <LoadingSpinner v-if="loading" />

    <div v-else class="course-grid">
      <CourseCard
        v-for="course in courses"
        :key="course.courseId"
        :course="course"
        :can-manage-enrollment="canManageEnrollment"
        :enrolled-offering-ids="enrolledOfferingIds"
        @view-details="viewDetails"
        @enroll-offering="enrollOffering"
        @unenroll-offering="unenrollOffering"
      />
    </div>
  </section>
</template>
