export interface IRecipeSearchResult {
  marmitonId: string;
  title: string;
  imageUrl: string;
  url: string;
  prepTime: number;
  difficulty: string;
  isFavorite: boolean;
}

export interface IRecipeDetail {
  marmitonId: string;
  title: string;
  imageUrl: string;
  url: string;
  prepTime: number;
  cookTime: number;
  servings: number;
  difficulty: string;
  description: string;
  isFavorite: boolean;
  ingredients: IIngredient[];
  steps: IStep[];
}

export interface IIngredient {
  name: string;
  quantity: number;
  unit: string;
}

export interface IStep {
  order: number;
  description: string;
}
