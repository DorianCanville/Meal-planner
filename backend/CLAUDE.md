# Backend API — Organisateur de repas

## 🏗️ Architecture

/backend
    /Controllers
    /BLL
    /DAL
    /Models
    /DTOs
    /Tests

---

## 🎮 Controllers
Responsables uniquement de :
- Recevoir requêtes HTTP
- Appeler la BLL
- Retourner des DTOs

Aucune logique métier ici.

---

## 🧠 BLL (Business Logic Layer)
Contient :
- Logique de scraping Marmiton
- Gestion favoris
- Consolidation des ingrédients
- Calcul liste de courses

---

## 🗄️ DAL (Data Access Layer)
Responsable uniquement :
- Accès base de données
- CRUD

---

## 🌐 Endpoints API

### Recettes
GET /api/recipes/search?query=
GET /api/recipes/{id}

### Planning
POST /api/planning
GET /api/planning?start=&end=

### Liste de courses
GET /api/shopping-list?start=&end=

---

## 🧪 Tests End-to-End
Les tests doivent vérifier :
- Scraping recette fonctionne
- Détail recette récupéré
- Liste de courses correctement consolidée
