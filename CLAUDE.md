# Projet : Organisateur de repas avec liste de courses automatique

## 🎯 Objectif
Application permettant de planifier des repas dans un calendrier et de générer automatiquement une liste de courses basée sur les recettes planifiées sur une période donnée.

Les recettes sont récupérées via scraping du site Marmiton.

---

## 🖥️ Stack Technique

### Frontend
- Framework : **Angular 21**
- Architecture modulaire
- Séparation stricte :
  - Fichiers d'affichage (HTML/CSS)
  - Fichiers de logique (TS)
- UI en **français**
- Variables et code en **anglais**

### Backend
- Technologie : **.NET 10 Web API**
- Architecture en couches :
  - Controllers
  - BLL (Business Logic Layer)
  - DAL (Data Access Layer)
- API REST
- Tests **End-to-End obligatoires**

---

## 📐 Layout de l'application

### Répartition écran
- **70% gauche** : Calendrier des repas planifiés
- **30% droite** : Panneau latéral avec onglets

### Onglet 1 — Recettes
- Barre de recherche Marmiton
- Affichage des résultats
- Système de favoris
- Consultation détail recette (scraping)

### Onglet 2 — Liste de courses
- Sélection date début / date fin
- Génération automatique des ingrédients consolidés
- Affichage liste de courses

---

## 🧾 Règles de nommage

| Élément | Convention |
|--------|------------|
| Variables publiques | camelCase |
| Variables privées | _camelCase |
| Méthodes | PascalCase |
| Classes | PascalCase |
| Interfaces | IPascalCase |
| Constantes | UPPER_CASE |

---

## 🧱 Bonnes pratiques obligatoires

### Angular
- Standalone components
- Smart / Dumb component pattern
- Services pour la logique métier
- Aucune logique lourde dans les composants d'affichage
- Typage strict
- RxJS correctement utilisé
- Dossiers par feature

### .NET
- Controllers = HTTP uniquement
- BLL = logique métier
- DAL = accès données uniquement
- DTOs entre couches
- Pas d'accès DB direct depuis Controller

---

## 🧪 Tests

Backend :
- Tests End-to-End obligatoires
- Vérifier :
  - Recherche recette
  - Détail recette
  - Génération liste de courses

---

## 🌍 Langue

| Partie | Langue |
|-------|--------|
| Interface utilisateur | Français |
| Code | Anglais |
