# EdWise Frontend (Vue 3)

Frontend for the EdWise MVP built with Vue 3 + Vite.  
This app connects to the ASP.NET Core backend API and supports:

- Authentication (register/login/logout)
- Role-based UI (Student/Admin)
- Course catalog and course details
- Student enroll/unenroll by term offering and My Courses filters
- Admin course management (create/edit/delete)
- Admin offering management (capacity, dates, enrollment open/closed)
- Admin view of enrolled students by offering with status filters

## Tech Stack

- Vue 3 (SFC, script setup)
- Vue Router
- Pinia
- Axios
- Vite

## Prerequisites

- Node.js 18+ (recommended LTS)
- npm 9+
- EdWise backend API running locally

## Run Locally

From `edwise-ui`:

```bash
npm install
npm run dev
```

App URL:

- `http://localhost:5173`

## Build for Production

```bash
npm run build
npm run preview
```

## Backend API Dependency

This frontend expects the backend at:

- `http://localhost:5207`

Configured in:

- `src/services/apiClient.js`

If your backend runs on a different port/host, update `baseURL` there.

## Authentication and Roles

Auth state is managed by Pinia in:

- `src/stores/authStore.js`

Behavior:

- JWT token is stored in `localStorage` as `edwise_token`.
- On app load, if token exists, frontend calls `GET /api/auth/me` to restore user context.
- `401` responses clear token and redirect to `/login`.
- Register creates Student users by backend policy.

Role-aware UI:

- Student:
  - Can enroll/unenroll by offering
  - Can see `My Courses`
- Admin:
  - Can manage courses
  - Can manage offerings per course
  - Can open offering-level student list (`View Students`)
  - Does not see student enrollment actions

## Routing

Routes are defined in:

- `src/router/index.js`

Main routes:

- `/` -> Home
- `/courses` -> Course catalog
- `/courses/:id` -> Course details
- `/login` -> Login
- `/register` -> Register
- `/my-courses` -> Student my courses (auth required)
- `/admin/courses` -> Admin courses (admin required)
- `/admin/courses/new` -> Create course (admin required)
- `/admin/courses/:id/edit` -> Edit course (admin required)
- `/admin/courses/:id` -> Course students view (admin required)
- `/forbidden` -> Access denied
- `/:pathMatch(.*)*` -> Not found

Guard behavior:

- Unauthenticated access to protected pages redirects to `/login`.
- Non-admin access to admin pages redirects to `/forbidden`.
- Authenticated users navigating to `/login` or `/register` are redirected to `/courses`.

## Project Structure

```text
src/
  components/
    AlertBanner.vue
    CourseCard.vue
    CourseTable.vue
    LoadingSpinner.vue
    Navbar.vue
  router/
    index.js
  services/
    apiClient.js
    authService.js
    courseService.js
    enrollmentService.js
  stores/
    authStore.js
  views/
    AdminCourseDetailView.vue
    AdminCourseFormView.vue
    AdminCoursesView.vue
    CourseDetailView.vue
    CoursesView.vue
    ForbiddenView.vue
    HomeView.vue
    LoginView.vue
    MyCoursesView.vue
    NotFoundView.vue
    RegisterView.vue
  App.vue
  main.js
```

## API Endpoints Used by Frontend

Auth:

- `POST /api/auth/register`
- `POST /api/auth/login`
- `GET /api/auth/me`

Courses:

- `GET /api/courses`
- `GET /api/courses/{id}`
- `POST /api/courses` (admin)
- `PUT /api/courses/{id}` (admin)
- `DELETE /api/courses/{id}` (admin)
- `POST /api/courses/{id}/offerings` (admin)
- `PUT /api/courses/{id}/offerings/{offeringId}` (admin)
- `DELETE /api/courses/{id}/offerings/{offeringId}` (admin)
- `GET /api/courses/{id}/enrollments?courseOfferingId=&status=` (admin)

Enrollments:

- `POST /api/enrollments` (`courseOfferingId` payload)
- `DELETE /api/enrollments/{courseOfferingId}`
- `GET /api/enrollments/my-courses?status=active|completed|all`

## Quick Manual Test Flow

1. Start backend (`http://localhost:5207`) and frontend (`http://localhost:5173`).
2. Register a student account from `/register`.
3. Login as student:
   - Browse courses
   - Enroll/unenroll by offering (term/year)
   - Verify `My Courses` filters (Active/Completed/All)
4. Login as admin (seeded admin from backend config):
   - Open `Admin Courses`
   - Create/edit/delete course
   - Create/edit/delete offerings (capacity + dates + enrollment open)
   - Click `View Students` on an offering
   - Verify status filters and empty state

## Troubleshooting

- Blank data / API errors:
  - Confirm backend is running on `http://localhost:5207`.
- CORS error in browser:
  - Confirm backend CORS allows `http://localhost:5173`.
- Redirect loops to login:
  - Clear `localStorage` token and login again.
- Role mismatch in UI:
  - Check backend role claims returned by `GET /api/auth/me`.
