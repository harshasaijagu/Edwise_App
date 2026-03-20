import apiClient from './apiClient'

export function getAll() {
  return apiClient.get('/api/courses')
}

export function getById(id) {
  return apiClient.get(`/api/courses/${id}`)
}

export function create(course) {
  return apiClient.post('/api/courses', course)
}

export function update(id, course) {
  return apiClient.put(`/api/courses/${id}`, course)
}

export function remove(id) {
  return apiClient.delete(`/api/courses/${id}`)
}

export function getEnrollmentsByCourse(id, params = {}) {
  return apiClient.get(`/api/courses/${id}/enrollments`, { params })
}

export function createOffering(courseId, payload) {
  return apiClient.post(`/api/courses/${courseId}/offerings`, payload)
}

export function updateOffering(courseId, offeringId, payload) {
  return apiClient.put(`/api/courses/${courseId}/offerings/${offeringId}`, payload)
}

export function removeOffering(courseId, offeringId) {
  return apiClient.delete(`/api/courses/${courseId}/offerings/${offeringId}`)
}
