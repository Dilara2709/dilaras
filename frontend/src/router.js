
import { createRouter, createWebHistory } from 'vue-router'
import TripList from './pages/TripList.vue'
import TripNew from './pages/TripNew.vue'
import Login from './pages/Login.vue'
import { getCurrentUser } from './api/auth.js'

export const router = createRouter({
  history: createWebHistory(),

  routes: [
    {
      path: '/',
      component: TripList,
      meta: { requiresAuth: true }
    },
    {
      path: '/new',
      component: TripNew,
      meta: {
        requiresAuth: true,
        roles: ['passenger']
      }
    },
    {
      path: '/login',
      component: Login
    },
    {
      path: '/:pathMatch(.*)*',
      redirect: '/'
    }
  ]
})

router.beforeEach(async (to) => {
  let user

  try {
    user = await getCurrentUser()
  } catch {
    if (to.path === '/login') {
      return true
    }

    return '/login'
  }

  if (to.meta.requiresAuth && !user) {
    return '/login'
  }

  if (to.path === '/login' && user) {
    return '/'
  }

  if (
    to.meta.roles &&
    !to.meta.roles.includes(user?.role)
  ) {
    return '/'
  }

  return true
})
