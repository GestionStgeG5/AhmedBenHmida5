import api from './api'

export function getCandidatures() {
  return api.get('/candidatures')
}

export function getCandidatureDetail(id) {
  return api.get(`/candidatures/${id}`)
}

export function getCandidatureHistorique(id) {
  return api.get(`/candidatures/${id}/historique`)
}

export function createCandidature(payload) {
  return api.post('/candidatures', payload)
}

export function updateCandidatureStatut(id, statut) {
  return api.put(`/candidatures/${id}/statut`, { statut })
}

export function addCommentaire(id, commentaire) {
  return api.post(`/candidatures/${id}/commentaire`, { commentaire })
}
