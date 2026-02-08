import { Component, Input, Output, EventEmitter } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IPlannedMeal, MEAL_TYPE_LABELS } from '../../../../core/models/planning.model';

/**
 * Dumb component: displays a single day cell in the calendar.
 * No logic — receives data via @Input and emits events via @Output.
 */
@Component({
  selector: 'app-calendar-day',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './calendar-day.html',
  styleUrl: './calendar-day.scss'
})
export class CalendarDayComponent {
  @Input() date: Date = new Date();
  @Input() meals: IPlannedMeal[] = [];
  @Input() isToday = false;
  @Input() isCurrentMonth = true;

  @Output() removeMeal = new EventEmitter<number>();
  @Output() dayClicked = new EventEmitter<Date>();

  readonly mealTypeLabels = MEAL_TYPE_LABELS;

  OnDayClick(): void {
    this.dayClicked.emit(this.date);
  }

  OnRemoveMeal(mealId: number, event: Event): void {
    event.stopPropagation();
    this.removeMeal.emit(mealId);
  }
}
