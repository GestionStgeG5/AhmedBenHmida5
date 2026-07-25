import api from './api'

export function getStageOffers() {
  return api.get('/stageoffers')
}

export function createStageOffer(payload) {
  return api.post('/stageoffers', payload)
}
