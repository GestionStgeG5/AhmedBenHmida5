import api from './api'

export function getStagiaires() {
  return api.get('/stagiaires')
}

export function createStagiaire(payload) {
  return api.post('/stagiaires', payload)
}
