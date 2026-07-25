<template>
  <div class="dashboard">
    <header>
      <h1>Tableau de bord</h1>
      <div class="header-actions">
        <router-link to="/stages" class="stages-btn">Offres de stage</router-link>
        <router-link to="/candidatures" class="stages-btn">Candidatures</router-link>
        <button class="logout-btn" @click="handleLogout">Déconnexion</button>
      </div>
    </header>

    <main>
      <p class="welcome">
        Bienvenue, <strong>{{ authStore.user?.fullName }}</strong>
        <span class="badge">{{ authStore.user?.role }}</span>
      </p>

      <AdminDashboard v-if="authStore.role === 'Admin'" :data="dashboardData" />
      <UserDashboard v-else :data="dashboardData" />
    </main>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import api from '../services/api'
import AdminDashboard from './AdminDashboard.vue'
import UserDashboard from './UserDashboard.vue'

const router = useRouter()
const authStore = useAuthStore()
const dashboardData = ref(null)

onMounted(async () => {
  try {
    const response = await api.get('/dashboard')
    dashboardData.value = response.data
  } catch (err) {
    // L'intercepteur axios gère déjà la redirection en cas de 401
    console.error(err)
  }
})

function handleLogout() {
  authStore.logout()
  router.push('/login')
}
</script>

<style scoped>
.dashboard {
  min-height: 100vh;
  background: #f4f6fb;
}
header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  background: white;
  padding: 1rem 2rem;
  box-shadow: 0 2px 6px rgba(0, 0, 0, 0.08);
}
h1 {
  margin: 0;
  color: #182848;
  font-size: 1.4rem;
}
.logout-btn {
  background: #c0392b;
  color: white;
  border: none;
  padding: 0.5rem 1.2rem;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.95rem;
}
.logout-btn:hover {
  background: #a93226;
}
.header-actions {
  display: flex;
  gap: 1rem;
  align-items: center;
}
.stages-btn {
  background: #4b6cb7;
  color: white;
  text-decoration: none;
  padding: 0.5rem 1.2rem;
  border-radius: 6px;
  font-size: 0.95rem;
}
.stages-btn:hover {
  background: #3a5595;
}
main {
  padding: 2rem;
  max-width: 800px;
  margin: 0 auto;
}
.welcome {
  font-size: 1.1rem;
  color: #333;
}
.badge {
  margin-left: 0.6rem;
  background: #4b6cb7;
  color: white;
  padding: 0.2rem 0.6rem;
  border-radius: 12px;
  font-size: 0.75rem;
  vertical-align: middle;
}
</style>
