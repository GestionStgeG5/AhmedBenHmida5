<template>
  <div class="page">
    <header>
      <h1>Détail de la candidature</h1>
      <div class="header-actions">
        <router-link to="/candidatures" class="link-btn">← Candidatures</router-link>
        <button class="logout-btn" @click="handleLogout">Déconnexion</button>
      </div>
    </header>

    <main v-if="candidature">
      <p v-if="globalError" class="error">{{ globalError }}</p>
      <p v-if="globalSuccess" class="success">{{ globalSuccess }}</p>

      <!-- Informations du candidat -->
      <section class="info-section">
        <div class="card-header">
          <h2>{{ candidature.prenom }} {{ candidature.nom }}</h2>
          <span class="status-badge" :class="statutClass(candidature.statut)">
            {{ candidature.statut }}
          </span>
        </div>

        <ul class="info-list">
          <li><strong>Email :</strong> {{ candidature.email }}</li>
          <li><strong>Téléphone :</strong> {{ candidature.telephone }}</li>
          <li><strong>Offre associée :</strong> {{ candidature.offreTitre || '—' }}</li>
          <li>
            <strong>Date de candidature :</strong>
            {{ formatDate(candidature.dateCandidature) }}
          </li>
        </ul>

        <div class="actions">
          <template v-if="candidature.statut === 'En attente'">
            <button class="accept-btn" @click="changeStatut('Acceptée')">Accepter</button>
            <button class="refuse-btn" @click="changeStatut('Refusée')">Refuser</button>
          </template>

          <button
            v-if="candidature.statut === 'Acceptée'"
            class="create-stagiaire-btn"
            @click="showStagiaireForm = !showStagiaireForm"
          >
            Créer un stagiaire
          </button>

          <span v-if="candidature.statut === 'Stage en cours'" class="info-text">
            ✅ Dossier stagiaire créé
          </span>
        </div>

        <!-- Formulaire de création de stagiaire -->
        <div v-if="showStagiaireForm" class="stagiaire-form">
          <h4>Créer le dossier stagiaire</h4>
          <p v-if="stagiaireError" class="error small">{{ stagiaireError }}</p>

          <form @submit.prevent="handleCreateStagiaire" novalidate>
            <div class="field-row">
              <div class="field">
                <label>Nom</label>
                <input :value="candidature.nom" type="text" disabled />
              </div>
              <div class="field">
                <label>Prénom</label>
                <input :value="candidature.prenom" type="text" disabled />
              </div>
            </div>
            <div class="field-row">
              <div class="field">
                <label>Email</label>
                <input :value="candidature.email" type="email" disabled />
              </div>
              <div class="field">
                <label>Téléphone</label>
                <input :value="candidature.telephone" type="text" disabled />
              </div>
            </div>
            <div class="field-row">
              <div class="field">
                <label>Département *</label>
                <input v-model.trim="stagiaireForm.departement" type="text" />
                <span v-if="stagiaireFieldErrors.departement" class="field-error">
                  {{ stagiaireFieldErrors.departement }}
                </span>
              </div>
              <div class="field">
                <label>Encadrant *</label>
                <input v-model.trim="stagiaireForm.encadrant" type="text" />
                <span v-if="stagiaireFieldErrors.encadrant" class="field-error">
                  {{ stagiaireFieldErrors.encadrant }}
                </span>
              </div>
            </div>
            <div class="field-row">
              <div class="field">
                <label>Date de début *</label>
                <input v-model="stagiaireForm.dateDebut" type="date" />
                <span v-if="stagiaireFieldErrors.dateDebut" class="field-error">
                  {{ stagiaireFieldErrors.dateDebut }}
                </span>
              </div>
              <div class="field">
                <label>Date de fin *</label>
                <input v-model="stagiaireForm.dateFin" type="date" />
                <span v-if="stagiaireFieldErrors.dateFin" class="field-error">
                  {{ stagiaireFieldErrors.dateFin }}
                </span>
              </div>
            </div>
            <div class="form-actions">
              <button type="submit" :disabled="creatingStagiaire">
                {{ creatingStagiaire ? 'Création...' : 'Valider la création du stagiaire' }}
              </button>
              <button type="button" class="cancel-btn" @click="showStagiaireForm = false">
                Annuler
              </button>
            </div>
          </form>
        </div>
      </section>

      <!-- Ajout d'un commentaire -->
      <section class="comment-section">
        <h3>Ajouter un commentaire</h3>
        <form class="comment-form" @submit.prevent="handleAddCommentaire" novalidate>
          <input
            v-model.trim="commentaireText"
            type="text"
            placeholder="Ajouter une note ou un commentaire..."
          />
          <button type="submit" :disabled="addingCommentaire">Ajouter</button>
        </form>
      </section>

      <!-- Section Historique -->
      <section class="historique-section">
        <h2>Historique</h2>

        <p v-if="loadingHistorique">Chargement de l'historique...</p>
        <p v-else-if="historiqueTrie.length === 0">Aucun événement pour le moment.</p>

        <table v-else class="historique-table">
          <thead>
            <tr>
              <th>Date</th>
              <th>Action</th>
              <th>Détails</th>
              <th>Utilisateur</th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="entry in historiqueTrie" :key="entry.id">
              <td>{{ formatDate(entry.date) }}</td>
              <td>
                <span class="action-badge" :class="actionClass(entry.action)">
                  {{ entry.action }}
                </span>
              </td>
              <td>{{ entry.details || '—' }}</td>
              <td>{{ entry.utilisateur }}</td>
            </tr>
          </tbody>
        </table>
      </section>
    </main>

    <main v-else-if="loading">
      <p>Chargement...</p>
    </main>
  </div>
</template>

<script setup>
import { ref, reactive, computed, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import {
  getCandidatureDetail,
  updateCandidatureStatut,
  addCommentaire
} from '../services/candidatures'
import { createStagiaire } from '../services/stagiaires'

const route = useRoute()
const router = useRouter()
const authStore = useAuthStore()

const candidature = ref(null)
const historique = ref([])
const loading = ref(false)
const loadingHistorique = ref(false)
const globalError = ref('')
const globalSuccess = ref('')

const showStagiaireForm = ref(false)
const stagiaireForm = reactive({
  departement: '',
  encadrant: '',
  dateDebut: '',
  dateFin: ''
})
const stagiaireFieldErrors = reactive({
  departement: '',
  encadrant: '',
  dateDebut: '',
  dateFin: ''
})
const stagiaireError = ref('')
const creatingStagiaire = ref(false)

const commentaireText = ref('')
const addingCommentaire = ref(false)

// L'historique est toujours affiché trié par date décroissante
const historiqueTrie = computed(() =>
  [...historique.value].sort((a, b) => new Date(b.date) - new Date(a.date))
)

onMounted(loadDetail)

async function loadDetail() {
  loading.value = true
  loadingHistorique.value = true
  try {
    const response = await getCandidatureDetail(route.params.id)
    candidature.value = response.data
    historique.value = response.data.historique || []
  } catch (err) {
    globalError.value = 'Impossible de charger cette candidature.'
  } finally {
    loading.value = false
    loadingHistorique.value = false
  }
}

function formatDate(dateStr) {
  if (!dateStr) return '—'
  const d = new Date(dateStr)
  return d.toLocaleString('fr-FR', {
    day: '2-digit',
    month: '2-digit',
    year: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
}

function statutClass(statut) {
  return {
    'badge-attente': statut === 'En attente',
    'badge-acceptee': statut === 'Acceptée',
    'badge-refusee': statut === 'Refusée',
    'badge-encours': statut === 'Stage en cours'
  }
}

function actionClass(action) {
  return {
    'action-creation': action === 'Création',
    'action-statut': action === 'Statut modifié',
    'action-commentaire': action === 'Commentaire'
  }
}

async function changeStatut(statut) {
  globalError.value = ''
  try {
    await updateCandidatureStatut(candidature.value.id, statut)
    candidature.value.statut = statut
    await loadDetail() // recharge pour afficher la nouvelle entrée d'historique
  } catch (err) {
    globalError.value = 'Impossible de mettre à jour le statut.'
  }
}

function validateStagiaireForm() {
  stagiaireFieldErrors.departement = stagiaireForm.departement ? '' : 'Le département est obligatoire'
  stagiaireFieldErrors.encadrant = stagiaireForm.encadrant ? '' : "L'encadrant est obligatoire"
  stagiaireFieldErrors.dateDebut = stagiaireForm.dateDebut ? '' : 'La date de début est obligatoire'
  stagiaireFieldErrors.dateFin = stagiaireForm.dateFin ? '' : 'La date de fin est obligatoire'

  if (
    stagiaireForm.dateDebut &&
    stagiaireForm.dateFin &&
    new Date(stagiaireForm.dateFin) <= new Date(stagiaireForm.dateDebut)
  ) {
    stagiaireFieldErrors.dateFin = 'La date de fin doit être postérieure à la date de début'
  }

  return !Object.values(stagiaireFieldErrors).some((v) => v)
}

async function handleCreateStagiaire() {
  stagiaireError.value = ''
  if (!validateStagiaireForm()) return

  creatingStagiaire.value = true
  try {
    await createStagiaire({
      candidatureId: candidature.value.id,
      departement: stagiaireForm.departement,
      encadrant: stagiaireForm.encadrant,
      dateDebut: stagiaireForm.dateDebut,
      dateFin: stagiaireForm.dateFin
    })

    showStagiaireForm.value = false
    globalSuccess.value = 'Le stagiaire a été créé avec succès et lié à l\'offre associée.'
    await loadDetail()
  } catch (err) {
    stagiaireError.value =
      err.response?.data?.message || 'Erreur lors de la création du dossier stagiaire.'
  } finally {
    creatingStagiaire.value = false
  }
}

async function handleAddCommentaire() {
  if (!commentaireText.value) return

  addingCommentaire.value = true
  try {
    await addCommentaire(candidature.value.id, commentaireText.value)
    commentaireText.value = ''
    await loadDetail()
  } catch (err) {
    globalError.value = "Impossible d'ajouter le commentaire."
  } finally {
    addingCommentaire.value = false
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
  max-width: 900px;
  margin: 0 auto;
  padding: 2rem;
  display: flex;
  flex-direction: column;
  gap: 1.5rem;
}
.info-section,
.comment-section,
.historique-section {
  background: white;
  border-radius: 10px;
  padding: 1.5rem 2rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
}
.card-header h2 {
  margin: 0;
  color: #182848;
}
.status-badge {
  padding: 0.2rem 0.7rem;
  border-radius: 12px;
  font-size: 0.75rem;
  color: white;
}
.badge-attente { background: #f39c12; }
.badge-acceptee { background: #27ae60; }
.badge-refusee { background: #c0392b; }
.badge-encours { background: #4b6cb7; }

.info-list {
  list-style: none;
  padding: 0;
  margin: 1rem 0;
  display: flex;
  flex-direction: column;
  gap: 0.4rem;
  color: #444;
  font-size: 0.9rem;
}
.actions {
  display: flex;
  gap: 0.6rem;
  flex-wrap: wrap;
  align-items: center;
  margin-top: 0.5rem;
}
button {
  padding: 0.55rem 1.2rem;
  border: none;
  border-radius: 6px;
  cursor: pointer;
  font-size: 0.9rem;
}
button:disabled {
  opacity: 0.6;
  cursor: not-allowed;
}
.accept-btn { background: #27ae60; color: white; }
.refuse-btn { background: #c0392b; color: white; }
.create-stagiaire-btn { background: #4b6cb7; color: white; }
.info-text {
  font-size: 0.85rem;
  color: #1e7e34;
  font-weight: 600;
}
.stagiaire-form {
  margin-top: 1rem;
  padding: 1rem;
  background: #f9fafc;
  border-radius: 8px;
  border: 1px dashed #ccc;
}
.stagiaire-form h4 {
  margin-top: 0;
  color: #182848;
}
.field {
  display: flex;
  flex-direction: column;
  margin-bottom: 0.8rem;
  flex: 1;
}
.field-row {
  display: flex;
  gap: 1rem;
}
label {
  margin-bottom: 0.3rem;
  font-size: 0.85rem;
  color: #333;
}
input {
  padding: 0.5rem 0.65rem;
  border: 1px solid #ccc;
  border-radius: 6px;
  font-size: 0.9rem;
  font-family: inherit;
}
input:disabled {
  background: #f0f0f0;
  color: #666;
}
.field-error {
  color: #c0392b;
  font-size: 0.75rem;
  margin-top: 0.2rem;
}
.form-actions {
  display: flex;
  gap: 0.6rem;
  margin-top: 0.6rem;
}
.form-actions button[type='submit'] {
  background: #27ae60;
  color: white;
}
.cancel-btn {
  background: #eee;
  color: #333;
}
.comment-section h3 {
  margin-top: 0;
  color: #182848;
  font-size: 1rem;
}
.comment-form {
  display: flex;
  gap: 0.6rem;
}
.comment-form input {
  flex: 1;
}
.comment-form button {
  background: #4b6cb7;
  color: white;
}
.historique-section h2 {
  margin-top: 0;
  color: #182848;
  font-size: 1.15rem;
}
.historique-table {
  width: 100%;
  border-collapse: collapse;
  font-size: 0.85rem;
}
.historique-table th {
  text-align: left;
  padding: 0.5rem;
  border-bottom: 2px solid #eee;
  color: #666;
  font-weight: 600;
}
.historique-table td {
  padding: 0.6rem 0.5rem;
  border-bottom: 1px solid #f0f0f0;
  color: #333;
}
.action-badge {
  padding: 0.15rem 0.5rem;
  border-radius: 8px;
  font-size: 0.75rem;
  color: white;
}
.action-creation { background: #4b6cb7; }
.action-statut { background: #27ae60; }
.action-commentaire { background: #8e44ad; }

.success {
  color: #1e7e34;
  background: #e6f7ea;
  padding: 0.6rem 0.8rem;
  border-radius: 6px;
  font-size: 0.9rem;
}
.error {
  color: #c0392b;
  background: #fdecea;
  padding: 0.6rem 0.8rem;
  border-radius: 6px;
  font-size: 0.9rem;
}
.error.small {
  font-size: 0.8rem;
  padding: 0.4rem 0.6rem;
}
</style>
