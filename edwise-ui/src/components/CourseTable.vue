<script setup>
defineProps({
  courses: {
    type: Array,
    default: () => []
  }
})

const emit = defineEmits(['edit', 'delete', 'view-students'])
</script>

<template>
  <table class="course-table">
    <thead>
      <tr>
        <th>Title</th>
        <th>Description</th>
        <th>Created At</th>
        <th>Actions</th>
      </tr>
    </thead>
    <tbody>
      <tr v-for="course in courses" :key="course.courseId">
        <td>{{ course.title }}</td>
        <td>{{ course.description }}</td>
        <td>{{ new Date(course.createdAt).toLocaleString() }}</td>
        <td>
          <button type="button" @click="emit('view-students', course)">View Students</button>
          <button type="button" @click="emit('edit', course)">Edit</button>
          <button type="button" @click="emit('delete', course)">Delete</button>
        </td>
      </tr>
    </tbody>
  </table>
</template>
