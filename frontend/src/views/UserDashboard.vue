<template>
  <div class="user-panel">
    <h2>Espace Utilisateur</h2>
    <p>{{ data?.data || 'Chargement des données...' }}</p>
    <ul>
      <li>Mon profil</li>
      <li>Mes commandes / activités</li>
      <li>Paramètres du compte</li>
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
.user-panel {
  background: white;
  border-radius: 10px;
  padding: 1.5rem 2rem;
  margin-top: 1.5rem;
  box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
  border-left: 4px solid #27ae60;
}
h2 {
  margin-top: 0;
  color: #182848;
}
</style>
