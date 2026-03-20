# EdWise Frontend Architecture

## Overview

This document describes the architecture and data flow of the EdWise Vue.js frontend application.

## Tech Stack

- **Vue 3** - Composition API with `<script setup>`
- **Pinia** - State management
- **Vue Router** - Client-side routing with navigation guards
- **Axios** - HTTP client
- **Vite** - Build tool and dev server

---

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────────────────────────┐
│                              BROWSER                                             │
│  URL: http://localhost:5173                                                      │
└───────────────────────────────────┬─────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│  index.html                                                                      │
│  └── <div id="app"></div>  ←── Vue mounts here                                  │
│  └── <script src="main.js">                                                     │
└───────────────────────────────────┬─────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│  main.js  (Entry Point)                                                          │
│  ┌──────────────────────────────────────────────────────────────────────────┐   │
│  │  1. createApp(App)        → Create Vue instance with App.vue             │   │
│  │  2. app.use(createPinia()) → Install Pinia (enables stores)              │   │
│  │  3. app.use(router)       → Install Vue Router (enables navigation)      │   │
│  │  4. app.mount('#app')     → Render to DOM                                │   │
│  └──────────────────────────────────────────────────────────────────────────┘   │
└───────────────────────────────────┬─────────────────────────────────────────────┘
                                    │
                ┌───────────────────┴───────────────────┐
                │                                       │
                ▼                                       ▼
┌───────────────────────────────┐       ┌───────────────────────────────────────┐
│  PINIA (State Management)      │       │  VUE ROUTER (Navigation)              │
│  ┌───────────────────────────┐ │       │  ┌───────────────────────────────────┐│
│  │  stores/authStore.js      │ │       │  │  router/index.js                  ││
│  │  ├── token (JWT)          │ │       │  │  ├── Routes Definition            ││
│  │  ├── user (email, roles)  │ │       │  │  │   ├── /           → HomeView   ││
│  │  ├── isAuthenticated      │ │       │  │  │   ├── /courses    → CoursesView││
│  │  ├── isAdmin              │ │       │  │  │   ├── /login      → LoginView  ││
│  │  ├── initialize()         │ │◄──────│  │  │   ├── /my-courses → MyCoursesV ││
│  │  ├── login()              │ │       │  │  │   └── /admin/*    → Admin*     ││
│  │  ├── logout()             │ │       │  │  │                                ││
│  │  └── register()           │ │       │  │  └── Navigation Guards            ││
│  └───────────────────────────┘ │       │  │      ├── requiresAuth?            ││
│                                │       │  │      └── requiresAdmin?           ││
└───────────────────────────────┘       │  └───────────────────────────────────┘│
                                        └───────────────────────────────────────┘
                                                        │
                                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│  App.vue  (Root Component)                                                       │
│  ┌──────────────────────────────────────────────────────────────────────────┐   │
│  │  <script setup>                                                          │   │
│  │    onMounted → authStore.initialize()  ← Restore session on app load     │   │
│  │  </script>                                                               │   │
│  │                                                                          │   │
│  │  <template>                                                              │   │
│  │    <Navbar />           ← Always visible (uses authStore for state)      │   │
│  │    <RouterView />       ← Renders current route's view component         │   │
│  │  </template>                                                             │   │
│  └──────────────────────────────────────────────────────────────────────────┘   │
└───────────────────────────────────┬─────────────────────────────────────────────┘
                                    │
                ┌───────────────────┴───────────────────┐
                ▼                                       ▼
┌───────────────────────────────────┐   ┌───────────────────────────────────────┐
│  COMPONENTS (Reusable UI)          │   │  VIEWS (Page-level components)        │
│  components/                       │   │  views/                               │
│  ├── Navbar.vue                   │   │  ├── HomeView.vue         (/)         │
│  │   └── Uses authStore           │   │  ├── CoursesView.vue      (/courses)  │
│  ├── CourseCard.vue               │   │  ├── CourseDetailView.vue             │
│  │   └── Emits: view-details,     │   │  ├── LoginView.vue        (/login)    │
│  │       enroll, unenroll         │   │  ├── RegisterView.vue                 │
│  ├── CourseTable.vue (Admin)      │   │  ├── MyCoursesView.vue    (student)   │
│  │   └── Emits: edit, delete,     │   │  ├── AdminCoursesView.vue (admin)     │
│  │       view-students            │   │  ├── AdminCourseFormView.vue          │
│  ├── AlertBanner.vue              │   │  ├── AdminCourseDetailView.vue        │
│  └── LoadingSpinner.vue           │   │  ├── ForbiddenView.vue    (403)       │
│                                    │   │  └── NotFoundView.vue     (404)       │
└───────────────────────────────────┘   └───────────────────────────────────────┘
                                                        │
                                                        │ Views call services
                                                        ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│  SERVICES LAYER  (API Communication)                                             │
│  services/                                                                       │
│  ┌──────────────────────────────────────────────────────────────────────────┐   │
│  │  apiClient.js  (Axios instance)                                          │   │
│  │  ├── baseURL: http://localhost:5207                                      │   │
│  │  ├── Request Interceptor: Adds "Bearer {token}" header                   │   │
│  │  └── Response Interceptor: On 401 → clear token, redirect to /login      │   │
│  └──────────────────────────────────────────────────────────────────────────┘   │
│                          │                                                       │
│         ┌────────────────┼────────────────┐                                     │
│         ▼                ▼                ▼                                     │
│  ┌─────────────┐  ┌─────────────┐  ┌─────────────────┐                          │
│  │authService  │  │courseService│  │enrollmentService│                          │
│  │.js          │  │.js          │  │.js              │                          │
│  ├─────────────┤  ├─────────────┤  ├─────────────────┤                          │
│  │register()   │  │getAll()     │  │enroll()         │                          │
│  │login()      │  │getById()    │  │unenroll()       │                          │
│  │me()         │  │create()     │  │myCourses()      │                          │
│  │             │  │update()     │  │                 │                          │
│  │             │  │remove()     │  │                 │                          │
│  │             │  │getEnroll... │  │                 │                          │
│  │             │  │createOffer..│  │                 │                          │
│  └─────────────┘  └─────────────┘  └─────────────────┘                          │
└───────────────────────────────────┬─────────────────────────────────────────────┘
                                    │
                                    │ HTTP Requests (Axios)
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│  BACKEND API  (ASP.NET Core)                                                     │
│  http://localhost:5207                                                           │
│  ┌──────────────────────────────────────────────────────────────────────────┐   │
│  │  /api/auth/register    POST   │  /api/courses           GET/POST        │   │
│  │  /api/auth/login       POST   │  /api/courses/:id       GET/PUT/DELETE  │   │
│  │  /api/auth/me          GET    │  /api/courses/:id/offerings  POST/...   │   │
│  │                               │  /api/enrollments       POST/DELETE/GET │   │
│  └──────────────────────────────────────────────────────────────────────────┘   │
└───────────────────────────────────┬─────────────────────────────────────────────┘
                                    │
                                    ▼
┌─────────────────────────────────────────────────────────────────────────────────┐
│  DATABASE  (PostgreSQL)                                                          │
│  EdWiseDb                                                                        │
│  ├── AspNetUsers, AspNetRoles, AspNetUserRoles...                               │
│  ├── Courses                                                                    │
│  ├── CourseOfferings                                                            │
│  └── Enrollments                                                                │
└─────────────────────────────────────────────────────────────────────────────────┘
```

---

## Data Flow Examples

### User Login Flow

```
User clicks "Login" button
        │
        ▼
LoginView.vue
  │  calls authStore.login({ email, password })
  │
  ▼
authStore.js
  │  calls authService.login(credentials)
  │
  ▼
authService.js
  │  calls apiClient.post('/api/auth/login', payload)
  │
  ▼
apiClient.js
  │  Makes HTTP POST to backend
  │
  ▼
Backend: AuthController.cs
  │  Validates credentials, returns JWT
  │
  ▼
apiClient.js
  │  Returns response
  │
  ▼
authStore.js
  │  Stores token in localStorage
  │  Sets user = { email, roles }
  │
  ▼
LoginView.vue
  │  router.push('/courses')
  │
  ▼
Router
  │  Loads CoursesView.vue
  │
  ▼
Navbar.vue
  │  Reactively updates (now shows "Logout" + email)
```

### Auth Guard Flow

```
User navigates to /admin/courses
        │
        ▼
Router beforeEach Guard
  │  Check: route.meta.requiresAuth? → Yes
  │  Check: authStore.isAuthenticated? 
  │         ├── No  → Redirect to /login
  │         └── Yes → Continue
  │  Check: route.meta.requiresAdmin?  → Yes
  │  Check: authStore.isAdmin?
  │         ├── No  → Redirect to /forbidden
  │         └── Yes → Allow access
  │
  ▼
AdminCoursesView.vue loads
```

---

## Directory Structure

```
edwise-ui/
├── index.html              # HTML entry point
├── package.json            # Dependencies
├── vite.config.js          # Vite configuration
└── src/
    ├── main.js             # App bootstrap
    ├── App.vue             # Root component
    ├── style.css           # Global styles
    │
    ├── router/
    │   └── index.js        # Route definitions + guards
    │
    ├── stores/
    │   └── authStore.js    # Authentication state (Pinia)
    │
    ├── services/
    │   ├── apiClient.js    # Axios instance with interceptors
    │   ├── authService.js  # Auth API calls
    │   ├── courseService.js    # Course API calls
    │   └── enrollmentService.js # Enrollment API calls
    │
    ├── views/              # Page-level components (one per route)
    │   ├── HomeView.vue
    │   ├── CoursesView.vue
    │   ├── CourseDetailView.vue
    │   ├── LoginView.vue
    │   ├── RegisterView.vue
    │   ├── MyCoursesView.vue
    │   ├── AdminCoursesView.vue
    │   ├── AdminCourseFormView.vue
    │   ├── AdminCourseDetailView.vue
    │   ├── ForbiddenView.vue
    │   └── NotFoundView.vue
    │
    └── components/         # Reusable UI components
        ├── Navbar.vue
        ├── CourseCard.vue
        ├── CourseTable.vue
        ├── AlertBanner.vue
        └── LoadingSpinner.vue
```

---

## Layer Responsibilities

| Layer | Files | Responsibility |
|-------|-------|----------------|
| **Entry** | `index.html`, `main.js` | Bootstrap app, install plugins |
| **Root** | `App.vue` | Layout shell, initialize auth |
| **Router** | `router/index.js` | Define routes, protect with guards |
| **Store** | `stores/authStore.js` | Global auth state (token, user, login/logout) |
| **Services** | `services/*.js` | HTTP calls to backend API |
| **Views** | `views/*.vue` | Page-level components (one per route) |
| **Components** | `components/*.vue` | Reusable UI pieces (cards, tables, alerts) |

---

## Key Patterns Used

### 1. Composition API with `<script setup>`
All components use Vue 3's `<script setup>` syntax for cleaner, more concise code.

### 2. Pinia Store (Composition Style)
```javascript
export const useAuthStore = defineStore('auth', () => {
  const token = ref(...)
  const isAuthenticated = computed(() => ...)
  async function login() { ... }
  return { token, isAuthenticated, login }
})
```

### 3. Child-to-Parent Communication via Emits
```javascript
// Child (CourseCard.vue)
const emit = defineEmits(['enroll-offering'])
emit('enroll-offering', { course, offering })

// Parent (CoursesView.vue)
<CourseCard @enroll-offering="handleEnroll" />
```

### 4. Route Meta for Auth Guards
```javascript
{ 
  path: '/admin/courses', 
  component: AdminCoursesView, 
  meta: { requiresAuth: true, requiresAdmin: true } 
}
```

### 5. Axios Interceptors for Token Management
- Request interceptor: Automatically adds JWT to all requests
- Response interceptor: Handles 401 errors globally

---

## Running the App

```bash
# Install dependencies
npm install

# Start dev server (default: http://localhost:5173)
npm run dev

# Build for production
npm run build
```

**Note:** The backend API must be running on `http://localhost:5207` for the app to function.
