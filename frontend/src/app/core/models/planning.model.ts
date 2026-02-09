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

export const MEAL_TYPES = ['Lunch', 'Dinner'] as const;

export const MEAL_TYPE_LABELS: Record<string, string> = {
  Lunch: 'Midi',
  Dinner: 'Soir'
};
