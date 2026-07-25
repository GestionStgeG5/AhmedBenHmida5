<template>
  <div class="admin-panel">
    <h2>Espace Administrateur</h2>
    <p>{{ data?.data || 'Chargement des données...' }}</p>
    <ul>
      <li>Gestion des utilisateurs</li>
      <li>Statistiques globales</li>
      <li>Configuration du système</li>
    </ul>
  </div>
</template>

<script setup>
defineProps({
  data: {
    type: Object,
    default: null
  }
})
</script>

<style scoped>
.admin-panel {
  background: white;
  border-radius: 10px;
  padding: 1.5rem 2rem;
  margin-top: 1.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
  border-left: 4px solid #4b6cb7;
}
h2 {
  margin-top: 0;
  color: #182848;
}
</style>
