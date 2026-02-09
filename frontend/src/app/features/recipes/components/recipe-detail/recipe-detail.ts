import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { IRecipeDetail } from '../../../../core/models/recipe.model';
import { ICreatePlannedMeal, MEAL_TYPES, MEAL_TYPE_LABELS } from '../../../../core/models/planning.model';

/**
 * Dumb component: displays full recipe detail view.
 * Includes inline planning form (date + meal type).
 */
@Component({
  selector: 'app-recipe-detail',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './recipe-detail.html',
  styleUrl: './recipe-detail.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RecipeDetailComponent {
  @Input({ required: true }) recipe!: IRecipeDetail;

  @Output() goBack = new EventEmitter<void>();
  @Output() toggleFavorite = new EventEmitter<string>();
  @Output() addToPlanning = new EventEmitter<ICreatePlannedMeal>();

  planDate = '';
  planMealType: string = MEAL_TYPES[0];
  showPlanForm = false;

  readonly mealTypes = MEAL_TYPES;
  readonly mealTypeLabels = MEAL_TYPE_LABELS;

  OnDragStart(event: DragEvent): void {
    event.dataTransfer?.setData('text/plain', this.recipe.marmitonId);
    event.dataTransfer!.effectAllowed = 'copy';
  }

  OnGoBack(): void {
    this.goBack.emit();
  }

  OnToggleFavorite(): void {
    this.toggleFavorite.emit(this.recipe.marmitonId);
  }

  OnTogglePlanForm(): void {
    this.showPlanForm = !this.showPlanForm;
    if (this.showPlanForm && !this.planDate) {
      const today = new Date();
      this.planDate = `${today.getFullYear()}-${String(today.getMonth() + 1).padStart(2, '0')}-${String(today.getDate()).padStart(2, '0')}`;
    }
  }

  OnConfirmPlan(): void {
    if (!this.planDate) return;
    this.addToPlanning.emit({
      date: this.planDate,
      mealType: this.planMealType,
      marmitonId: this.recipe.marmitonId
    });
    this.showPlanForm = false;
  }
}
