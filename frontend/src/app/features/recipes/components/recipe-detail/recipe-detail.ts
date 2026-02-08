import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IRecipeDetail } from '../../../../core/models/recipe.model';

/**
 * Dumb component: displays full recipe detail view.
 */
@Component({
  selector: 'app-recipe-detail',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './recipe-detail.html',
  styleUrl: './recipe-detail.scss'
})
export class RecipeDetailComponent {
  @Input({ required: true }) recipe!: IRecipeDetail;

  @Output() goBack = new EventEmitter<void>();
  @Output() toggleFavorite = new EventEmitter<string>();
  @Output() addToPlanning = new EventEmitter<string>();

  OnGoBack(): void {
    this.goBack.emit();
  }

  OnToggleFavorite(): void {
    this.toggleFavorite.emit(this.recipe.marmitonId);
  }

  OnAddToPlanning(): void {
    this.addToPlanning.emit(this.recipe.marmitonId);
  }
}
