import { Component, Input, Output, EventEmitter, ChangeDetectionStrategy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IPlannedMeal, MEAL_TYPE_LABELS } from '../../../../core/models/planning.model';

export interface IMealDropEvent {
  date: Date;
  mealType: string;
  marmitonId: string;
  existingMealId?: number;
}

/**
 * Dumb component: displays a single day cell in the calendar.
 * Supports drop zones for Lunch (top) and Dinner (bottom).
 * Meal chips are draggable for rearranging within the calendar.
 */
@Component({
  selector: 'app-calendar-day',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './calendar-day.html',
  styleUrl: './calendar-day.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CalendarDayComponent {
  @Input() date: Date = new Date();
  @Input() meals: IPlannedMeal[] = [];
  @Input() isToday = false;
  @Input() isCurrentMonth = true;
  @Input() isDragging = false;

  @Output() removeMeal = new EventEmitter<number>();
  @Output() mealDropped = new EventEmitter<IMealDropEvent>();
  @Output() mealClicked = new EventEmitter<string>();

  dropZone: 'lunch' | 'dinner' | null = null;

  readonly mealTypeLabels = MEAL_TYPE_LABELS;

  get lunchMeals(): IPlannedMeal[] {
    return this.meals.filter(m => m.mealType === 'Lunch');
  }

  get dinnerMeals(): IPlannedMeal[] {
    return this.meals.filter(m => m.mealType === 'Dinner');
  }

  OnMealDragStart(event: DragEvent, meal: IPlannedMeal): void {
    event.stopPropagation();
    const payload = JSON.stringify({ marmitonId: meal.recipeMarmitonId, mealId: meal.id });
    event.dataTransfer!.setData('application/meal-move', payload);
    event.dataTransfer!.setData('text/plain', meal.recipeMarmitonId);
    event.dataTransfer!.effectAllowed = 'move';
  }

  OnDragOver(event: DragEvent, zone: 'lunch' | 'dinner'): void {
    event.preventDefault();
    const isMove = event.dataTransfer?.types.includes('application/meal-move');
    event.dataTransfer!.dropEffect = isMove ? 'move' : 'copy';
    this.dropZone = zone;
  }

  OnDragLeave(event: DragEvent): void {
    const related = event.relatedTarget as HTMLElement | null;
    const currentTarget = event.currentTarget as HTMLElement;
    if (!related || !currentTarget.contains(related)) {
      this.dropZone = null;
    }
  }

  OnDrop(event: DragEvent, zone: 'lunch' | 'dinner'): void {
    event.preventDefault();
    const mealType = zone === 'lunch' ? 'Lunch' : 'Dinner';

    const moveData = event.dataTransfer?.getData('application/meal-move');
    if (moveData) {
      const { marmitonId, mealId } = JSON.parse(moveData);
      this.mealDropped.emit({ date: this.date, mealType, marmitonId, existingMealId: mealId });
    } else {
      const marmitonId = event.dataTransfer?.getData('text/plain');
      if (marmitonId) {
        this.mealDropped.emit({ date: this.date, mealType, marmitonId });
      }
    }
    this.dropZone = null;
  }

  OnMealClick(marmitonId: string, event: Event): void {
    event.stopPropagation();
    this.mealClicked.emit(marmitonId);
  }

  OnRemoveMeal(mealId: number, event: Event): void {
    event.stopPropagation();
    this.removeMeal.emit(mealId);
  }
}
