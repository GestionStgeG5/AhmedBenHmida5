<template>
  <div class="page">
    <header>
      <h1>Candidatures</h1>
      <div class="header-actions">
        <router-link to="/stages" class="link-btn">Offres de stage</router-link>
        <router-link to="/dashboard" class="link-btn">← Tableau de bord</router-link>
        <button class="logout-btn" @click="handleLogout">Déconnexion</button>
      </div>
    </header>

    <main>
      <p v-if="globalError" class="error">{{ globalError }}</p>
      <p v-if="globalSuccess" class="success">{{ globalSuccess }}</p>

      <!-- Formulaire rapide pour simuler une nouvelle candidature (démo) -->
      <section class="form-section">
        <h2>Ajouter une candidature (démo)</h2>
        <form class="candidature-form" @submit.prevent="handleCreateCandidature" novalidate>
          <div class="field">
            <label>Nom *</label>
            <input v-model.trim="newCandidature.nom" type="text" />
          </div>
          <div class="field">
            <label>Prénom *</label>
            <input v-model.trim="newCandidature.prenom" type="text" />
          </div>
          <div class="field">
            <label>Email *</label>
            <input v-model.trim="newCandidature.email" type="email" />
          </div>
          <div class="field">
            <label>Téléphone *</label>
            <input v-model.trim="newCandidature.telephone" type="text" />
          </div>
          <div class="field">
            <label>Offre de stage *</label>
            <select v-model.number="newCandidature.stageOfferId">
              <option value="">-- Choisir une offre --</option>
              <option v-for="offer in offers" :key="offer.id" :value="offer.id">
                {{ offer.titre }}
              </option>
            </select>
          </div>
          <button type="submit" :disabled="creatingCandidature">
            {{ creatingCandidature ? 'Ajout...' : 'Ajouter la candidature' }}
          </button>
        </form>
      </section>

      <!-- Liste des candidatures -->
      <section class="list-section">
        <h2>Liste des candidatures ({{ candidatures.length }})</h2>

        <p v-if="loadingList">Chargement...</p>
        <p v-else-if="candidatures.length === 0">Aucune candidature pour le moment.</p>

        <div v-else class="candidatures-list">
          <article v-for="c in candidatures" :key="c.id" class="candidature-card">
            <div class="card-header">
              <h3>
                <router-link :to="`/candidatures/${c.id}`" class="candidate-link">
                  {{ c.prenom }} {{ c.nom }}
                </router-link>
              </h3>
              <span class="status-badge" :class="statutClass(c.statut)">{{ c.statut }}</span>
            </div>

            <p class="offre">Offre : <strong>{{ c.offreTitre || '—' }}</strong></p>
            <p class="contact">{{ c.email }} · {{ c.telephone }}</p>

            <div class="actions">
              <template v-if="c.statut === 'En attente'">
                <button class="accept-btn" @click="changeStatut(c, 'Acceptée')">Accepter</button>
                <button class="refuse-btn" @click="changeStatut(c, 'Refusée')">Refuser</button>
              </template>

              <button
                v-if="c.statut === 'Acceptée'"
                class="create-stagiaire-btn"
                @click="openStagiaireForm(c)"
              >
                Créer un stagiaire
              </button>

              <span v-if="c.statut === 'Stage en cours'" class="info-text">
                ✅ Dossier stagiaire créé
              </span>
            </div>

            <!-- Formulaire de création de stagiaire, pré-rempli -->
            <div v-if="activeCandidatureId === c.id" class="stagiaire-form">
              <h4>Créer le dossier stagiaire</h4>

              <p v-if="stagiaireError" class="error small">{{ stagiaireError }}</p>

              <form @submit.prevent="handleCreateStagiaire(c)" novalidate>
                <div class="field-row">
                  <div class="field">
                    <label>Nom</label>
                    <input :value="c.nom" type="text" disabled />
                  </div>
                  <div class="field">
                    <label>Prénom</label>
                    <input :value="c.prenom" type="text" disabled />
                  </div>
                </div>
                <div class="field-row">
                  <div class="field">
                    <label>Email</label>
                    <input :value="c.email" type="email" disabled />
                  </div>
                  <div class="field">
                    <label>Téléphone</label>
                    <input :value="c.telephone" type="text" disabled />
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
                  <button type="button" class="cancel-btn" @click="closeStagiaireForm">
                    Annuler
                  </button>
                </div>
              </form>
            </div>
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
import { getCandidatures, createCandidature, updateCandidatureStatut } from '../services/candidatures'
import { createStagiaire } from '../services/stagiaires'
import { getStageOffers } from '../services/stageOffers'

const router = useRouter()
const authStore = useAuthStore()

const candidatures = ref([])
const offers = ref([])
const loadingList = ref(false)
const globalError = ref('')
const globalSuccess = ref('')

const newCandidature = reactive({
  nom: '',
  prenom: '',
  email: '',
  telephone: '',
  stageOfferId: ''
})
const creatingCandidature = ref(false)

const activeCandidatureId = ref(null)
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

onMounted(async () => {
  await Promise.all([loadCandidatures(), loadOffers()])
})

async function loadCandidatures() {
  loadingList.value = true
  try {
    const response = await getCandidatures()
    candidatures.value = response.data
  } catch (err) {
    globalError.value = 'Impossible de charger les candidatures.'
  } finally {
    loadingList.value = false
  }
}

async function loadOffers() {
  try {
    const response = await getStageOffers()
    offers.value = response.data
  } catch (err) {
    // silencieux : la liste des offres n'est pas critique pour l'affichage principal
  }
}

function statutClass(statut) {
  return {
    'badge-attente': statut === 'En attente',
    'badge-acceptee': statut === 'Acceptée',
    'badge-refusee': statut === 'Refusée',
    'badge-encours': statut === 'Stage en cours'
  }
}

async function handleCreateCandidature() {
  globalError.value = ''
  globalSuccess.value = ''

  if (
    !newCandidature.nom ||
    !newCandidature.prenom ||
    !newCandidature.email ||
    !newCandidature.telephone ||
    !newCandidature.stageOfferId
  ) {
    globalError.value = 'Tous les champs sont obligatoires pour ajouter une candidature.'
    return
  }

  creatingCandidature.value = true
  try {
    const response = await createCandidature({ ...newCandidature })
    const offre = offers.value.find((o) => o.id === newCandidature.stageOfferId)
    candidatures.value.unshift({ ...response.data, offreTitre: offre?.titre })

    newCandidature.nom = ''
    newCandidature.prenom = ''
    newCandidature.email = ''
    newCandidature.telephone = ''
    newCandidature.stageOfferId = ''
    globalSuccess.value = 'Candidature ajoutée avec succès.'
  } catch (err) {
    globalError.value = err.response?.data?.message || "Erreur lors de l'ajout de la candidature."
  } finally {
    creatingCandidature.value = false
  }
}

async function changeStatut(candidature, statut) {
  globalError.value = ''
  try {
    await updateCandidatureStatut(candidature.id, statut)
    candidature.statut = statut
  } catch (err) {
    globalError.value = 'Impossible de mettre à jour le statut.'
  }
}

function openStagiaireForm(candidature) {
  stagiaireError.value = ''
  stagiaireForm.departement = ''
  stagiaireForm.encadrant = ''
  stagiaireForm.dateDebut = ''
  stagiaireForm.dateFin = ''
  Object.keys(stagiaireFieldErrors).forEach((k) => (stagiaireFieldErrors[k] = ''))
  activeCandidatureId.value = candidature.id
}

function closeStagiaireForm() {
  activeCandidatureId.value = null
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

async function handleCreateStagiaire(candidature) {
  stagiaireError.value = ''

  if (!validateStagiaireForm()) {
    return
  }

  creatingStagiaire.value = true
  try {
    await createStagiaire({
      candidatureId: candidature.id,
      departement: stagiaireForm.departement,
      encadrant: stagiaireForm.encadrant,
      dateDebut: stagiaireForm.dateDebut,
      dateFin: stagiaireForm.dateFin
    })

    // Le statut de la candidature passe à "Stage en cours"
    candidature.statut = 'Stage en cours'
    activeCandidatureId.value = null
    globalSuccess.value = `Le stagiaire ${candidature.prenom} ${candidature.nom} a été créé avec succès et lié à l'offre "${candidature.offreTitre}".`
  } catch (err) {
    stagiaireError.value =
      err.response?.data?.message || 'Erreur lors de la création du dossier stagiaire.'
  } finally {
    creatingStagiaire.value = false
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
  gap: 2rem;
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
.candidature-form {
  display: flex;
  flex-wrap: wrap;
  gap: 1rem;
  align-items: flex-end;
}
.field {
  display: flex;
  flex-direction: column;
  min-width: 160px;
  flex: 1;
}
.field-row {
  display: flex;
  gap: 1rem;
}
.field-row .field {
  flex: 1;
}
label {
  margin-bottom: 0.3rem;
  font-size: 0.85rem;
  color: #333;
}
input,
select {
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
input:focus,
select:focus {
  outline: none;
  border-color: #4b6cb7;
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
.candidature-form button[type='submit'] {
  background: #4b6cb7;
  color: white;
  height: fit-content;
}
.field-error {
  color: #c0392b;
  font-size: 0.75rem;
  margin-top: 0.2rem;
}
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
.candidatures-list {
  display: flex;
  flex-direction: column;
  gap: 1rem;
}
.candidature-card {
  border: 1px solid #eee;
  border-left: 4px solid #4b6cb7;
  border-radius: 8px;
  padding: 1rem 1.2rem;
}
.card-header {
  display: flex;
  justify-content: space-between;
  align-items: flex-start;
}
.card-header h3 {
  margin: 0;
  font-size: 1.05rem;
  color: #182848;
}
.candidate-link {
  color: #182848;
  text-decoration: none;
}
.candidate-link:hover {
  text-decoration: underline;
  color: #4b6cb7;
}
.status-badge {
  padding: 0.15rem 0.6rem;
  border-radius: 10px;
  font-size: 0.7rem;
  white-space: nowrap;
  color: white;
}
.badge-attente {
  background: #f39c12;
}
.badge-acceptee {
  background: #27ae60;
}
.badge-refusee {
  background: #c0392b;
}
.badge-encours {
  background: #4b6cb7;
}
.offre {
  font-size: 0.85rem;
  margin: 0.4rem 0 0.1rem;
  color: #444;
}
.contact {
  font-size: 0.8rem;
  color: #666;
  margin: 0 0 0.6rem;
}
.actions {
  display: flex;
  gap: 0.6rem;
  flex-wrap: wrap;
  align-items: center;
}
.accept-btn {
  background: #27ae60;
  color: white;
}
.refuse-btn {
  background: #c0392b;
  color: white;
}
.create-stagiaire-btn {
  background: #4b6cb7;
  color: white;
}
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
  font-size: 1rem;
}
.form-actions {
  display: flex;
  gap: 0.6rem;
  margin-top: 0.8rem;
}
.form-actions button[type='submit'] {
  background: #27ae60;
  color: white;
}
.cancel-btn {
  background: #eee;
  color: #333;
}
</style>
