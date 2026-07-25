import { createRouter, createWebHistory } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import Login from '../views/Login.vue'
import Dashboard from '../views/Dashboard.vue'
import StageOffers from '../views/StageOffers.vue'
import Candidatures from '../views/Candidatures.vue'
import CandidatureDetail from '../views/CandidatureDetail.vue'

const routes = [
  { path: '/', redirect: '/login' },
  { path: '/login', name: 'Login', component: Login, meta: { requiresGuest: true } },
  { path: '/dashboard', name: 'Dashboard', component: Dashboard, meta: { requiresAuth: true } },
  { path: '/stages', name: 'StageOffers', component: StageOffers, meta: { requiresAuth: true } },
  { path: '/candidatures', name: 'Candidatures', component: Candidatures, meta: { requiresAuth: true } },
  {
    path: '/candidatures/:id',
    name: 'CandidatureDetail',
    component: CandidatureDetail,
    meta: { requiresAuth: true }
  },
  // Toute route inconnue redirige vers la connexion
  { path: '/:pathMatch(.*)*', redirect: '/login' }
]

const router = createRouter({
  history: createWebHistory(),
  routes
})

// Garde de navigation globale : protège les routes non authentifiées
router.beforeEach((to, from, next) => {
  const authStore = useAuthStore()

  if (to.meta.requiresAuth && !authStore.isAuthenticated) {
    next('/login')
  } else if (to.meta.requiresGuest && authStore.isAuthenticated) {
    next('/dashboard')
  } else {
    next()
  }
})

export default router
