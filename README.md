# Système de gestion de stages
## Vue.js + C# (.NET 8) + PostgreSQL

Ce projet contient quatre modules :

1. **Authentification** (Login / JWT / Dashboard par rôle / Déconnexion / routes protégées)
2. **Gestion des offres de stage** (formulaire de création + liste, persistées en PostgreSQL)
3. **Candidatures & Stagiaires** (acceptation de candidature → création automatique d'un dossier stagiaire)
4. **Historique des candidatures** (traçabilité automatique de toutes les actions)

## Critères d'acceptation couverts — Module Historique

- Une section **"Historique"** est visible sur la **page de détail d'une candidature**
  (`/candidatures/:id`)
- L'historique affiche pour chaque entrée : **Date, Action** (Statut modifié, Commentaire,
  Création...), **Utilisateur** ayant effectué l'action
- L'historique est **trié par date décroissante** (l'événement le plus récent en premier),
  aussi bien côté serveur (`OrderByDescending`) que côté client (par sécurité)
- **Chaque changement de statut est automatiquement tracé** : que ce soit via Accepter/Refuser
  dans `CandidaturesController`, ou via la création d'un stagiaire (passage à
  "Stage en cours") dans `StagiairesController` — aucune action manuelle requise

## Structure du projet

```
projet-login/
├── backend/AuthApi/       -> API ASP.NET Core (C#), JWT + EF Core + PostgreSQL
└── frontend/               -> Application Vue 3 (Vite + Pinia + Vue Router)
```

## Comptes de démonstration (authentification)

| Email               | Mot de passe | Rôle  |
|----------------------|---------------|-------|
| admin@example.com    | Admin123!     | Admin |
| user@example.com     | User123!      | User  |

## Données de démonstration pré-chargées

Au premier démarrage, la base est automatiquement peuplée avec :
- 1 offre de stage : *"Développeur Full-Stack Junior"*
- 2 candidatures liées à cette offre :
  - **Yassine Ben Salah** → statut **"Acceptée"**, avec déjà 2 entrées d'historique
    (Création, puis Statut modifié En attente → Acceptée)
  - **Sarra Trabelsi** → statut **"En attente"**, avec 1 entrée d'historique (Création)

Cela permet de tester le flux complet, historique compris, sans rien créer manuellement.

## Prérequis

- [.NET SDK 8.0](https://dotnet.microsoft.com/download)
- [Node.js 18+](https://nodejs.org/) et npm
- **PostgreSQL** installé et démarré

## 0. Préparer la base de données PostgreSQL

Ne crée PAS `stages_db` toi-même si tu veux repartir propre — le backend s'en charge
automatiquement au démarrage et y insère toutes les tables + données de démonstration.

Si `stages_db` existe déjà et pose problème (tables manquantes), supprime-la puis relance
le backend :
```bash
psql -U postgres -c "DROP DATABASE stages_db;"
```

### Configurer la chaîne de connexion
Le fichier `backend/AuthApi/appsettings.json` contient :
```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Port=5432;Database=stages_db;Username=postgres;Password=postgres"
}
```
Adapte `Username` / `Password` / `Port` selon ta configuration PostgreSQL.

## 1. Lancer le backend (API C#)

```bash
cd backend/AuthApi
dotnet restore
dotnet run
```

L'API démarre sur **http://localhost:5000**. Swagger : **http://localhost:5000/swagger**.

## 2. Lancer le frontend (Vue.js)

Dans un **second terminal** :

```bash
cd frontend
npm install
npm run dev
```

L'application démarre sur **http://localhost:5173** (build déjà testé, aucune erreur).

## 3. Tester le module Historique

1. Connecte-toi (`admin@example.com` / `Admin123!`)
2. Depuis le tableau de bord, clique sur **"Candidatures"**
3. Clique sur le **nom** de Yassine Ben Salah (lien cliquable) → tu arrives sur sa page de détail
4. Descends jusqu'à la section **"Historique"** : tu vois un tableau avec Date, Action,
   Détails, Utilisateur — trié du plus récent au plus ancien
5. Clique sur **"Accepter"** ou **"Refuser"** sur la candidature de Sarra Trabelsi (depuis la
   liste ou sa page de détail) → une nouvelle ligne **"Statut modifié"** apparaît
   immédiatement en haut de son historique
6. Ajoute un commentaire libre depuis la page de détail → une entrée **"Commentaire"**
   s'ajoute aussi à l'historique
7. Sur la fiche de Yassine (statut "Acceptée"), clique **"Créer un stagiaire"**, remplis le
   formulaire et valide → le statut passe à "Stage en cours" **et** une nouvelle ligne
   d'historique "Statut modifié : Acceptée -> Stage en cours" apparaît automatiquement

## Détails techniques

### Backend (C#)
- **Modèle** `HistoriqueCandidature` (CandidatureId, Date, Action, Details, Utilisateur)
- **CandidaturesController** :
  - `GET /api/candidatures/{id}` → détail de la candidature + son historique complet
    (trié `OrderByDescending(h => h.Date)`)
  - `GET /api/candidatures/{id}/historique` → historique seul, trié par date décroissante
  - `POST /api/candidatures` → ajoute automatiquement une entrée **"Création"**
  - `PUT /api/candidatures/{id}/statut` → ajoute automatiquement une entrée
    **"Statut modifié"** avec le détail `ancien -> nouveau`
  - `POST /api/candidatures/{id}/commentaire` → ajoute une entrée **"Commentaire"** libre
- **StagiairesController** : lors de la création d'un stagiaire, ajoute lui aussi
  automatiquement une entrée **"Statut modifié"** (`Acceptée -> Stage en cours`) dans la
  même transaction que le changement de statut
- L'utilisateur ayant effectué l'action est **automatiquement extrait du token JWT**
  (claim email), jamais saisi manuellement — garantit la fiabilité de la traçabilité
- Toutes les routes sont protégées par `[Authorize]`

### Frontend (Vue 3)
- **CandidatureDetail.vue** (route `/candidatures/:id`) :
  - Affiche les informations du candidat, les actions (Accepter/Refuser/Créer un stagiaire),
    un champ pour ajouter un commentaire
  - Section **Historique** sous forme de tableau (Date formatée, badge coloré par type
    d'Action, Détails, Utilisateur), toujours triée par date décroissante côté client
    (`computed` avec `.sort()`) en plus du tri déjà fait côté serveur
  - Chaque action (accepter/refuser/créer un stagiaire/commenter) recharge automatiquement
    la page pour afficher la nouvelle entrée d'historique immédiatement
- Depuis **Candidatures.vue**, le nom de chaque candidat est un lien cliquable vers sa page
  de détail

## Build de production du frontend

```bash
cd frontend
npm run build
```

## ⚠️ Remarque sur le stockage du token JWT
Le token est stocké dans `localStorage` pour la simplicité de cette démo. Pour une sécurité
renforcée en production, préférez un cookie **HttpOnly + Secure + SameSite** généré par le backend.
