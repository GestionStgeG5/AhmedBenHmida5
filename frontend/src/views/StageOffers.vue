<template>
  <div class="page">
    <header>
      <h1>Offres de stage</h1>
      <div class="header-actions">
        <router-link to="/dashboard" class="link-btn">← Tableau de bord</router-link>
        <router-link to="/candidatures" class="link-btn">Candidatures</router-link>
        <button class="logout-btn" @click="handleLogout">Déconnexion</button>
      </div>
    </header>

    <main>
      <section class="form-section">
        <h2>Créer une nouvelle offre</h2>

        <p v-if="successMessage" class="success">{{ successMessage }}</p>
        <p v-if="globalError" class="error">{{ globalError }}</p>

        <form @submit.prevent="handleSubmit" novalidate>
          <div class="field">
            <label for="titre">Intitulé du poste *</label>
            <input
              id="titre"
              v-model.trim="form.titre"
              type="text"
              placeholder="ex : Développeur Full-Stack Junior"
            />
            <span v-if="errors.titre" class="field-error">{{ errors.titre }}</span>
          </div>

          <div class="field">
            <label for="departement">Département / Service *</label>
            <input
              id="departement"
              v-model.trim="form.departement"
              type="text"
              placeholder="ex : Direction Informatique"
            />
            <span v-if="errors.departement" class="field-error">{{ errors.departement }}</span>
          </div>

          <div class="field">
            <label for="description">Description détaillée du stage *</label>
            <textarea
              id="description"
              v-model.trim="form.description"
              rows="4"
              placeholder="Décrivez les missions, l'environnement de travail, les objectifs du stage..."
            ></textarea>
            <span v-if="errors.description" class="field-error">{{ errors.description }}</span>
          </div>

          <div class="field">
            <label for="technologies">Technologies requises</label>
            <input
              id="technologies"
              v-model.trim="form.technologiesRequises"
              type="text"
              placeholder="ex : Vue.js, C#, PostgreSQL"
            />
          </div>

          <div class="field-row">
            <div class="field">
              <label for="duree">Durée du stage (en mois)</label>
              <input id="duree" v-model.number="form.dureeMois" type="number" min="1" max="24" />
            </div>

            <div class="field">
              <label for="niveau">Niveau d'étude requis</label>
              <select id="niveau" v-model="form.niveauEtude">
                <option value="">Non spécifié</option>
                <option value="Bac+2">Bac+2</option>
                <option value="Bac+3">Bac+3</option>
                <option value="Bac+4">Bac+4</option>
                <option value="Bac+5">Bac+5</option>
                <option value="Doctorat">Doctorat</option>
              </select>
            </div>

            <div class="field">
              <label for="postes">Nombre de postes disponibles</label>
              <input id="postes" v-model.number="form.nombrePostes" type="number" min="1" max="100" />
            </div>
          </div>

          <button type="submit" :disabled="loading">
            {{ loading ? 'Publication en cours...' : "Publier l'offre" }}
          </button>
        </form>
      </section>

      <section class="list-section">
        <h2>Liste des offres publiées ({{ offers.length }})</h2>

        <p v-if="loadingList">Chargement des offres...</p>
        <p v-else-if="offers.length === 0">Aucune offre de stage pour le moment.</p>

        <div v-else class="offers-grid">
          <article v-for="offer in offers" :key="offer.id" class="offer-card">
            <div class="offer-header">
              <h3>{{ offer.titre }}</h3>
              <span class="status-badge">{{ offer.statut }}</span>
            </div>
            <p class="departement">{{ offer.departement }}</p>
            <p class="description">{{ offer.description }}</p>

            <ul class="meta">
              <li v-if="offer.technologiesRequises">
                <strong>Technologies :</strong> {{ offer.technologiesRequises }}
              </li>
              <li><strong>Durée :</strong> {{ offer.dureeMois }} mois</li>
              <li v-if="offer.niveauEtude">
                <strong>Niveau requis :</strong> {{ offer.niveauEtude }}
              </li>
              <li><strong>Postes disponibles :</strong> {{ offer.nombrePostes }}</li>
            </ul>
          </article>
        </div>
      </section>
    </main>
  </div>
</template>

<script setup>
import { ref, reactive, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { getStageOffers, createStageOffer } from '../services/stageOffers'

const router = useRouter()
const authStore = useAuthStore()

const form = reactive({
  titre: '',
  departement: '',
  description: '',
  technologiesRequises: '',
  dureeMois: 3,
  niveauEtude: '',
  nombrePostes: 1
})

const errors = reactive({
  titre: '',
  departement: '',
  description: ''
})

const offers = ref([])
const loading = ref(false)
const loadingList = ref(false)
const successMessage = ref('')
const globalError = ref('')

onMounted(loadOffers)

async function loadOffers() {
  loadingList.value = true
  try {
    const response = await getStageOffers()
    offers.value = response.data
  } catch (err) {
    globalError.value = "Impossible de charger la liste des offres."
  } finally {
    loadingList.value = false
  }
}

function validate() {
  errors.titre = form.titre ? '' : "L'intitulé du poste est obligatoire"
  errors.departement = form.departement ? '' : 'Le département/service est obligatoire'
  errors.description =
    form.description && form.description.length >= 10
      ? ''
      : 'La description détaillée est obligatoire (10 caractères minimum)'

  return !errors.titre && !errors.departement && !errors.description
}

async function handleSubmit() {
  successMessage.value = ''
  globalError.value = ''

  if (!validate()) {
    return
  }

  loading.value = true
  try {
    const response = await createStageOffer({
      titre: form.titre,
      departement: form.departement,
      description: form.description,
      technologiesRequises: form.technologiesRequises || null,
      dureeMois: form.dureeMois,
      niveauEtude: form.niveauEtude || null,
      nombrePostes: form.nombrePostes
    })

    // L'offre créée apparaît immédiatement dans la liste, sans recharger la page
    offers.value.unshift(response.data)

    successMessage.value = `L'offre "${response.data.titre}" a été publiée avec succès !`

    // Réinitialise le formulaire
    form.titre = ''
    form.departement = ''
    form.description = ''
    form.technologiesRequises = ''
    form.dureeMois = 3
    form.niveauEtude = ''
    form.nombrePostes = 1
  } catch (err) {
    if (err.response?.status === 400) {
      globalError.value = err.response.data?.message || 'Certains champs sont invalides.'
    } else {
      globalError.value = 'Une erreur est survenue lors de la publication. Veuillez réessayer.'
    }
  } finally {
    loading.value = false
  }
}

function handleLogout() {
  authStore.logout()
  router.push('/login')
}
</script>

<style scoped>
.page {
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
.header-actions {
  display: flex;
  gap: 1rem;
  align-items: center;
}
.link-btn {
  color: #4b6cb7;
  text-decoration: none;
  font-size: 0.9rem;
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
main {
  max-width: 1000px;
  margin: 0 auto;
  padding: 2rem;
  display: flex;
  flex-direction: column;
  gap: 2.5rem;
}
.form-section,
.list-section {
  background: white;
  border-radius: 10px;
  padding: 1.5rem 2rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
}
h2 {
  margin-top: 0;
  color: #182848;
  font-size: 1.15rem;
}
.field {
  display: flex;
  flex-direction: column;
  margin-bottom: 1rem;
}
.field-row {
  display: flex;
  gap: 1rem;
}
.field-row .field {
  flex: 1;
}
label {
  margin-bottom: 0.35rem;
  font-size: 0.9rem;
  color: #333;
}
input,
textarea,
select {
  padding: 0.55rem 0.7rem;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 0.95rem;
  font-family: inherit;
}
input:focus,
textarea:focus,
select:focus {
  outline: none;
  border-color: #4b6cb7;
}
.field-error {
  color: #c0392b;
  font-size: 0.8rem;
  margin-top: 0.25rem;
}
button[type='submit'] {
  margin-top: 0.5rem;
  padding: 0.7rem 1.5rem;
  border: none;
  border-radius: 6px;
  background: #4b6cb7;
  color: white;
  font-size: 1rem;
  cursor: pointer;
}
button[type='submit']:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
.success {
  color: #1e7e34;
  background: #e6f7ea;
  padding: 0.6rem 0.8rem;
  border-radius: 6px;
  font-size: 0.9rem;
  margin-bottom: 1rem;
}
.error {
  color: #c0392b;
  background: #fdecea;
  padding: 0.6rem 0.8rem;
  border-radius: 6px;
  font-size: 0.9rem;
  margin-bottom: 1rem;
}
.offers-grid {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(280px, 1fr));
  gap: 1rem;
}
.offer-card {
  border: 1px solid #eee;
  border-left: 4px solid #4b6cb7;
  border-radius: 8px;
  padding: 1rem 1.2rem;
}
.offer-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
  gap: 0.5rem;
}
.offer-header h3 {
  margin: 0;
  font-size: 1.05rem;
  color: #182848;
}
.status-badge {
  background: #27ae60;
  color: white;
  padding: 0.15rem 0.6rem;
  border-radius: 10px;
  font-size: 0.7rem;
  white-space: nowrap;
}
.departement {
  color: #4b6cb7;
  font-size: 0.85rem;
  font-weight: 600;
  margin: 0.3rem 0;
}
.description {
  font-size: 0.9rem;
  color: #444;
  margin: 0.5rem 0;
}
.meta {
  list-style: none;
  padding: 0;
  margin: 0.5rem 0 0;
  font-size: 0.8rem;
  color: #555;
  display: flex;
  flex-direction: column;
  gap: 0.2rem;
}
</style>
