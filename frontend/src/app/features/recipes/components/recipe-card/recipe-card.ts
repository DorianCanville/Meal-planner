import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IRecipeSearchResult } from '../../../../core/models/recipe.model';

/**
 * Dumb component: displays a recipe search result card.
 */
@Component({
  selector: 'app-recipe-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './recipe-card.html',
  styleUrl: './recipe-card.scss'
})
export class RecipeCardComponent {
  @Input({ required: true }) recipe!: IRecipeSearchResult;

  @Output() viewDetail = new EventEmitter<string>();
  @Output() toggleFavorite = new EventEmitter<string>();
  @Output() addToPlanning = new EventEmitter<string>();

  OnViewDetail(): void {
    this.viewDetail.emit(this.recipe.marmitonId);
  }

  OnToggleFavorite(event: Event): void {
    event.stopPropagation();
    this.toggleFavorite.emit(this.recipe.marmitonId);
  }

  OnAddToPlanning(event: Event): void {
    event.stopPropagation();
    this.addToPlanning.emit(this.recipe.marmitonId);
  }
}
