<script setup>
const props = defineProps({
  course: {
    type: Object,
    required: true
  },
  canManageEnrollment: {
    type: Boolean,
    default: false
  },
  enrolledOfferingIds: {
    type: Object,
    required: true
  }
})

const emit = defineEmits(['view-details', 'enroll-offering', 'unenroll-offering'])

function isEnrolled(courseOfferingId) {
  return props.enrolledOfferingIds.has(courseOfferingId)
}
</script>

<template>
  <article class="course-card">
    <h3>{{ course.title }}</h3>
    <p>{{ course.description }}</p>
    <small>Created: {{ new Date(course.createdAt).toLocaleString() }}</small>
    <ul v-if="course.offerings?.length" class="offering-list">
      <li v-for="offering in course.offerings" :key="offering.courseOfferingId" class="offering-item">
        <div>
          <strong>{{ offering.term }} {{ offering.year }}</strong>
          <small>
            {{ offering.activeEnrollmentCount }}/{{ offering.capacity }} enrolled • {{ offering.seatsLeft }} seats left
          </small>
        </div>
        <button
          v-if="canManageEnrollment"
          type="button"
          :disabled="(!isEnrolled(offering.courseOfferingId) && offering.seatsLeft <= 0) || !offering.isEnrollmentOpen"
          @click="
            isEnrolled(offering.courseOfferingId)
              ? emit('unenroll-offering', { course, offering })
              : emit('enroll-offering', { course, offering })
          "
        >
          {{
            !offering.isEnrollmentOpen
              ? 'Closed'
              : isEnrolled(offering.courseOfferingId)
                ? 'Unenroll'
                : offering.seatsLeft <= 0
                  ? 'Class Full'
                  : 'Enroll'
          }}
        </button>
      </li>
    </ul>
    <p v-else class="muted-text">No offerings published yet.</p>
    <div class="course-actions">
      <button type="button" @click="emit('view-details', course)">View Details</button>
    </div>
  </article>
</template>
