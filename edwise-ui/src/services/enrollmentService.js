import apiClient from './apiClient'

export function enroll(courseOfferingId) {
  return apiClient.post('/api/enrollments', { courseOfferingId })
}

export function unenroll(courseOfferingId) {
  return apiClient.delete(`/api/enrollments/${courseOfferingId}`)
}

export function myCourses(status = 'active') {
  return apiClient.get('/api/enrollments/my-courses', { params: { status } })
}
