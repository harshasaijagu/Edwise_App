import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/authStore'
import HomeView from '../views/HomeView.vue'
import CoursesView from '../views/CoursesView.vue'
import CourseDetailView from '../views/CourseDetailView.vue'
import LoginView from '../views/LoginView.vue'
import RegisterView from '../views/RegisterView.vue'
import MyCoursesView from '../views/MyCoursesView.vue'
import AdminCoursesView from '../views/AdminCoursesView.vue'
import AdminCourseFormView from '../views/AdminCourseFormView.vue'
import AdminCourseDetailView from '../views/AdminCourseDetailView.vue'
import ForbiddenView from '../views/ForbiddenView.vue'
import NotFoundView from '../views/NotFoundView.vue'

const routes = [
  { path: '/', name: 'home', component: HomeView },
  { path: '/courses', name: 'courses', component: CoursesView },
  { path: '/courses/:id', name: 'course-detail', component: CourseDetailView, props: true },
  { path: '/login', name: 'login', component: LoginView },
  { path: '/register', name: 'register', component: RegisterView },
  { path: '/my-courses', name: 'my-courses', component: MyCoursesView, meta: { requiresAuth: true } },
  { path: '/admin/courses', name: 'admin-courses', component: AdminCoursesView, meta: { requiresAuth: true, requiresAdmin: true } },
  { path: '/admin/courses/new', name: 'admin-course-create', component: AdminCourseFormView, meta: { requiresAuth: true, requiresAdmin: true } },
  { path: '/admin/courses/:id/edit', name: 'admin-course-edit', component: AdminCourseFormView, props: true, meta: { requiresAuth: true, requiresAdmin: true } },
  { path: '/admin/courses/:id', name: 'admin-course-detail', component: AdminCourseDetailView, props: true, meta: { requiresAuth: true, requiresAdmin: true } },
  { path: '/forbidden', name: 'forbidden', component: ForbiddenView },
  { path: '/:pathMatch(.*)*', name: 'not-found', component: NotFoundView }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

router.beforeEach(async (to) => {
  const authStore = useAuthStore()
  await authStore.initialize()

  if (authStore.isAuthenticated && (to.name === 'login' || to.name === 'register')) {
    return { name: 'courses' }
  }

  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    return { name: 'login', query: { redirect: to.fullPath } }
  }

  if (to.meta.requiresAdmin && !authStore.isAdmin) {
    return { name: 'forbidden' }
  }

  return true
})

export default router
