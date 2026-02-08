import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { MEAL_TYPES, MEAL_TYPE_LABELS, ICreatePlannedMeal } from '../../../../core/models/planning.model';

/**
 * Dumb component: dialog for selecting date and meal type when planning a recipe.
 */
@Component({
  selector: 'app-plan-dialog',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './plan-dialog.html',
  styleUrl: './plan-dialog.scss'
})
export class PlanDialogComponent {
  @Input({ required: true }) marmitonId!: string;

  @Output() confirm = new EventEmitter<ICreatePlannedMeal>();
  @Output() cancel = new EventEmitter<void>();

  selectedDate = new Date().toISOString().split('T')[0];
  selectedMealType = 'Lunch';
  readonly mealTypes = MEAL_TYPES;
  readonly mealTypeLabels = MEAL_TYPE_LABELS;

  OnConfirm(): void {
    this.confirm.emit({
      date: this.selectedDate,
      mealType: this.selectedMealType,
      marmitonId: this.marmitonId
    });
  }

  OnCancel(): void {
    this.cancel.emit();
  }
}
