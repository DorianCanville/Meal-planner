# Frontend Angular — Organisateur de repas

## 🧩 Architecture

Structure par feature :

/features
    /calendar
    /recipes
    /shopping-list

Chaque feature contient :
- components (affichage)
- containers (logique)
- services
- models

---

## 🗓️ Module Calendar
Affiche les recettes planifiées sur un calendrier occupant 70% de la largeur.

Responsabilités :
- Affichage visuel du planning
- Drag & Drop futur possible
- Aucun appel API direct (via service)

---

## 🍲 Module Recipes
Onglet recettes dans le panneau droit.

Fonctions :
- Recherche Marmiton via API
- Affichage résultats
- Ajout aux favoris
- Consultation détail recette

---

## 🛒 Module Shopping List
Onglet liste de courses.

Fonctions :
- Sélection date début / fin
- Appel API consolidation ingrédients
- Affichage liste groupée

---

## 🔌 Services Angular
Les services :
- Centralisent les appels API
- Gèrent les modèles
- Aucun traitement métier complexe dans les composants

---

## 🎨 UI
- Interface en français
- Design responsive
- Séparation claire calendrier / panneau latéral
