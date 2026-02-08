export interface IPlannedMeal {
  id: number;
  date: string;
  mealType: string;
  recipeMarmitonId: string;
  recipeTitle: string;
  recipeImageUrl: string;
}

export interface ICreatePlannedMeal {
  date: string;
  mealType: string;
  marmitonId: string;
}

export const MEAL_TYPES = ['Breakfast', 'Lunch', 'Dinner', 'Snack'] as const;

export const MEAL_TYPE_LABELS: Record<string, string> = {
  Breakfast: 'Petit-déjeuner',
  Lunch: 'Déjeuner',
  Dinner: 'Dîner',
  Snack: 'Collation'
};
