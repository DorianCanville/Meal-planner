import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IRecipeSearchResult } from '../../../../core/models/recipe.model';

/**
 * Dumb component: displays a recipe search result card.
 * Supports drag & drop for meal planning.
 */
@Component({
  selector: 'app-recipe-card',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './recipe-card.html',
  styleUrl: './recipe-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RecipeCardComponent {
  @Input({ required: true }) recipe!: IRecipeSearchResult;

  @Output() viewDetail = new EventEmitter<string>();
  @Output() toggleFavorite = new EventEmitter<string>();

  OnViewDetail(): void {
    this.viewDetail.emit(this.recipe.marmitonId);
  }

  OnToggleFavorite(event: Event): void {
    event.stopPropagation();
    this.toggleFavorite.emit(this.recipe.marmitonId);
  }

  OnDragStart(event: DragEvent): void {
    event.dataTransfer?.setData('text/plain', this.recipe.marmitonId);
    event.dataTransfer!.effectAllowed = 'copy';
  }
}
