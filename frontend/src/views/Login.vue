<template>
  <div class="login-page">
    <form class="login-card" @submit.prevent="handleSubmit" novalidate>
      <h1>Connexion</h1>

      <label for="email">Email</label>
      <input
        id="email"
        v-model.trim="email"
        type="email"
        required
        placeholder="vous@exemple.com"
        autocomplete="username"
      />

      <label for="password">Mot de passe</label>
      <input
        id="password"
        v-model="password"
        type="password"
        required
        placeholder="••••••••"
        autocomplete="current-password"
      />

      <p v-if="errorMessage" class="error">{{ errorMessage }}</p>

      <button type="submit" :disabled="loading">
        {{ loading ? 'Connexion...' : 'Se connecter' }}
      </button>

      <p class="hint">
        Démo : admin@example.com / Admin123! ou user@example.com / User123!
      </p>
    </form>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'

const email = ref('')
const password = ref('')
const errorMessage = ref('')
const loading = ref(false)

const router = useRouter()
const authStore = useAuthStore()

async function handleSubmit() {
  errorMessage.value = ''

  // Validation basique côté client (les champs sont obligatoires)
  if (!email.value || !password.value) {
    errorMessage.value = 'Email et mot de passe sont obligatoires'
    return
  }

  loading.value = true
  try {
    await authStore.login(email.value, password.value)
    // Redirection vers le tableau de bord (le contenu s'adapte au rôle)
    router.push('/dashboard')
  } catch (err) {
    if (err.response?.status === 401) {
      errorMessage.value = err.response.data?.message || 'Email ou mot de passe incorrect'
    } else {
      errorMessage.value = 'Une erreur est survenue. Veuillez réessayer.'
    }
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.login-page {
  min-height: 100vh;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, #4b6cb7, #182848);
}
.login-card {
  background: white;
  padding: 2.5rem;
  border-radius: 12px;
  box-shadow: 0 10px 30px rgba(0, 0, 0, 0.2);
  width: 100%;
  max-width: 380px;
  display: flex;
  flex-direction: column;
}
h1 {
  margin: 0 0 1.5rem;
  text-align: center;
  color: #182848;
}
label {
  margin-top: 1rem;
  margin-bottom: 0.35rem;
  font-size: 0.9rem;
  color: #333;
}
input {
  padding: 0.6rem 0.75rem;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 1rem;
}
input:focus {
  outline: none;
  border-color: #4b6cb7;
}
button {
  margin-top: 1.5rem;
  padding: 0.7rem;
  border: none;
  border-radius: 6px;
  background: #4b6cb7;
  color: white;
  font-size: 1rem;
  cursor: pointer;
}
button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
.error {
  color: #c0392b;
  background: #fdecea;
  padding: 0.5rem;
  border-radius: 6px;
  font-size: 0.9rem;
  margin-top: 1rem;
}
.hint {
  margin-top: 1rem;
  font-size: 0.75rem;
  color: #888;
  text-align: center;
}
</style>
