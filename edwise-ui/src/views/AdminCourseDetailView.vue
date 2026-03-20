<script setup>
import { computed, onMounted, reactive, ref } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import AlertBanner from '../components/AlertBanner.vue'
import LoadingSpinner from '../components/LoadingSpinner.vue'
import * as courseService from '../services/courseService'

const route = useRoute()
const router = useRouter()
const loading = ref(false)
const savingOffering = ref(false)
const errorMessage = ref('')
const successMessage = ref('')
const course = ref(null)
const selectedOfferingId = ref('')
const statusFilter = ref('active')
const editingOfferingId = ref(null)

const offeringForm = reactive({
  term: 'Fall',
  year: new Date().getFullYear(),
  capacity: 60,
  startsOn: '',
  endsOn: '',
  isEnrollmentOpen: true
})

const students = computed(() => course.value?.students ?? [])
const offerings = computed(() => course.value?.offerings ?? [])

async function loadCourseEnrollmentDetails() {
  loading.value = true
  errorMessage.value = ''

  try {
    // #region agent log
    fetch('http://127.0.0.1:7877/ingest/47e9801f-a54e-4c39-9de5-8e7986aee19e',{method:'POST',headers:{'Content-Type':'application/json','X-Debug-Session-Id':'c1b990'},body:JSON.stringify({sessionId:'c1b990',runId:'pre-fix-1',hypothesisId:'H1_H2_H4',location:'AdminCourseDetailView.vue:loadCourseEnrollmentDetails:beforeRequest',message:'Loading course enrollments request started',data:{courseId:route.params.id,selectedOfferingId:selectedOfferingId.value || null,statusFilter:statusFilter.value},timestamp:Date.now()})}).catch(()=>{})
    // #endregion
    const params = {
      status: statusFilter.value
    }

    if (selectedOfferingId.value) {
      params.courseOfferingId = Number(selectedOfferingId.value)
    }

    const response = await courseService.getEnrollmentsByCourse(route.params.id, params)
    // #region agent log
    fetch('http://127.0.0.1:7877/ingest/47e9801f-a54e-4c39-9de5-8e7986aee19e',{method:'POST',headers:{'Content-Type':'application/json','X-Debug-Session-Id':'c1b990'},body:JSON.stringify({sessionId:'c1b990',runId:'pre-fix-1',hypothesisId:'H3_H4',location:'AdminCourseDetailView.vue:loadCourseEnrollmentDetails:success',message:'Course enrollments response received',data:{courseId:response?.data?.courseId ?? null,courseOfferingId:response?.data?.courseOfferingId ?? null,studentsCount:Array.isArray(response?.data?.students) ? response.data.students.length : null,offeringsCount:Array.isArray(response?.data?.offerings) ? response.data.offerings.length : null,statusFilter:response?.data?.statusFilter ?? null},timestamp:Date.now()})}).catch(()=>{})
    // #endregion
    course.value = response.data
    selectedOfferingId.value = response.data.courseOfferingId ? String(response.data.courseOfferingId) : ''
  } catch (error) {
    // #region agent log
    fetch('http://127.0.0.1:7877/ingest/47e9801f-a54e-4c39-9de5-8e7986aee19e',{method:'POST',headers:{'Content-Type':'application/json','X-Debug-Session-Id':'c1b990'},body:JSON.stringify({sessionId:'c1b990',runId:'pre-fix-1',hypothesisId:'H1_H2',location:'AdminCourseDetailView.vue:loadCourseEnrollmentDetails:catch',message:'Course enrollments request failed',data:{status:error?.response?.status ?? null,errorMessage:error?.response?.data?.message ?? null,errorDataType:error?.response?.data ? typeof error.response.data : null},timestamp:Date.now()})}).catch(()=>{})
    // #endregion
    if (error?.response?.status === 404) {
      errorMessage.value = 'Course not found.'
      return
    }

    errorMessage.value = error?.response?.data?.message || 'Could not load course enrollments.'
  } finally {
    loading.value = false
  }
}

function resetOfferingForm() {
  editingOfferingId.value = null
  offeringForm.term = 'Fall'
  offeringForm.year = new Date().getFullYear()
  offeringForm.capacity = 60
  offeringForm.startsOn = ''
  offeringForm.endsOn = ''
  offeringForm.isEnrollmentOpen = true
}

function setOfferingForEdit(offering) {
  editingOfferingId.value = offering.courseOfferingId
  offeringForm.term = offering.term
  offeringForm.year = offering.year
  offeringForm.capacity = offering.capacity
  offeringForm.startsOn = offering.startsOn.slice(0, 10)
  offeringForm.endsOn = offering.endsOn.slice(0, 10)
  offeringForm.isEnrollmentOpen = offering.isEnrollmentOpen
}

async function saveOffering() {
  errorMessage.value = ''
  successMessage.value = ''
  savingOffering.value = true

  const payload = {
    term: offeringForm.term,
    year: Number(offeringForm.year),
    capacity: Number(offeringForm.capacity),
    startsOn: new Date(offeringForm.startsOn).toISOString(),
    endsOn: new Date(offeringForm.endsOn).toISOString(),
    isEnrollmentOpen: offeringForm.isEnrollmentOpen
  }

  try {
    if (editingOfferingId.value) {
      await courseService.updateOffering(route.params.id, editingOfferingId.value, payload)
      successMessage.value = 'Offering updated successfully.'
    } else {
      await courseService.createOffering(route.params.id, payload)
      successMessage.value = 'Offering created successfully.'
    }
    resetOfferingForm()
    await loadCourseEnrollmentDetails()
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not save offering.'
  } finally {
    savingOffering.value = false
  }
}

async function handleDeleteOffering(offering) {
  if (!window.confirm(`Delete offering ${offering.term} ${offering.year}?`)) return

  errorMessage.value = ''
  successMessage.value = ''
  try {
    await courseService.removeOffering(route.params.id, offering.courseOfferingId)
    successMessage.value = 'Offering deleted successfully.'
    if (selectedOfferingId.value === String(offering.courseOfferingId)) {
      selectedOfferingId.value = ''
    }
    await loadCourseEnrollmentDetails()
  } catch (error) {
    errorMessage.value = error?.response?.data?.message || 'Could not delete offering.'
  }
}

function goBack() {
  router.push('/admin/courses')
}

onMounted(() => {
  loadCourseEnrollmentDetails()
})
</script>

<template>
  <section class="page">
    <button type="button" @click="goBack">Back to Admin Courses</button>
    <h1>Course Students</h1>

    <AlertBanner :message="errorMessage" />
    <AlertBanner :message="successMessage" type="success" />
    <LoadingSpinner v-if="loading" />

    <div v-else-if="course">
      <article class="card">
        <h2>{{ course.title }}</h2>
        <p>{{ course.description }}</p>
        <small>Created: {{ new Date(course.createdAt).toLocaleString() }}</small>
      </article>

      <h3>Offerings</h3>
      <table v-if="offerings.length > 0" class="course-table">
        <thead>
          <tr>
            <th>Term</th>
            <th>Dates</th>
            <th>Seats</th>
            <th>Enrollment</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="offering in offerings" :key="offering.courseOfferingId">
            <td>{{ offering.term }} {{ offering.year }}</td>
            <td>
              {{ new Date(offering.startsOn).toLocaleDateString() }} -
              {{ new Date(offering.endsOn).toLocaleDateString() }}
            </td>
            <td>{{ offering.activeEnrollmentCount }}/{{ offering.capacity }} ({{ offering.seatsLeft }} left)</td>
            <td>{{ offering.isEnrollmentOpen ? 'Open' : 'Closed' }}</td>
            <td>
              <button
                type="button"
                @click="
                  selectedOfferingId = String(offering.courseOfferingId);
                  loadCourseEnrollmentDetails()
                "
              >
                View Students
              </button>
              <button type="button" @click="setOfferingForEdit(offering)">Edit</button>
              <button type="button" @click="handleDeleteOffering(offering)">Delete</button>
            </td>
          </tr>
        </tbody>
      </table>
      <p v-else>No offerings created yet.</p>

      <h3>{{ editingOfferingId ? 'Edit Offering' : 'Create Offering' }}</h3>
      <form class="form-grid" @submit.prevent="saveOffering">
        <div>
          <label for="term">Term</label>
          <select id="term" v-model="offeringForm.term" required>
            <option value="Spring">Spring</option>
            <option value="Summer">Summer</option>
            <option value="Fall">Fall</option>
          </select>
        </div>
        <div>
          <label for="year">Year</label>
          <input id="year" v-model.number="offeringForm.year" type="number" min="2000" max="2100" required />
        </div>
        <div>
          <label for="capacity">Capacity</label>
          <input id="capacity" v-model.number="offeringForm.capacity" type="number" min="1" required />
        </div>
        <div>
          <label for="startsOn">Starts On</label>
          <input id="startsOn" v-model="offeringForm.startsOn" type="date" required />
        </div>
        <div>
          <label for="endsOn">Ends On</label>
          <input id="endsOn" v-model="offeringForm.endsOn" type="date" required />
        </div>
        <div>
          <label>
            <input v-model="offeringForm.isEnrollmentOpen" type="checkbox" />
            Enrollment Open
          </label>
        </div>
        <div class="actions">
          <button type="submit" :disabled="savingOffering">
            {{ savingOffering ? 'Saving...' : editingOfferingId ? 'Update Offering' : 'Create Offering' }}
          </button>
          <button v-if="editingOfferingId" type="button" @click="resetOfferingForm">Cancel Edit</button>
        </div>
      </form>

      <h3>Enrolled Students</h3>
      <div class="actions">
        <label for="offeringFilter">Offering</label>
        <select id="offeringFilter" v-model="selectedOfferingId" @change="loadCourseEnrollmentDetails">
          <option value="">Auto (latest)</option>
          <option v-for="offering in offerings" :key="offering.courseOfferingId" :value="String(offering.courseOfferingId)">
            {{ offering.term }} {{ offering.year }}
          </option>
        </select>

        <label for="statusFilter">Status</label>
        <select id="statusFilter" v-model="statusFilter" @change="loadCourseEnrollmentDetails">
          <option value="active">Active</option>
          <option value="completed">Completed</option>
          <option value="all">All</option>
        </select>
      </div>
      <p v-if="students.length === 0">No enrollments yet.</p>

      <table v-else class="course-table">
        <thead>
          <tr>
            <th>Email</th>
            <th>User ID</th>
            <th>Enrolled At</th>
            <th>Status</th>
            <th>Completed At</th>
          </tr>
        </thead>
        <tbody>
          <tr v-for="student in students" :key="`${student.userId}-${student.enrolledAt}`">
            <td>{{ student.email || 'N/A' }}</td>
            <td>{{ student.userId }}</td>
            <td>{{ new Date(student.enrolledAt).toLocaleString() }}</td>
            <td>{{ student.status }}</td>
            <td>{{ student.completedAt ? new Date(student.completedAt).toLocaleString() : '-' }}</td>
          </tr>
        </tbody>
      </table>
    </div>
  </section>
</template>
