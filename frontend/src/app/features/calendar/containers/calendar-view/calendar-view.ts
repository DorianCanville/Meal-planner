import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subject, takeUntil } from 'rxjs';
import { CalendarDayComponent } from '../../components/calendar-day/calendar-day';
import { PlanningService } from '../../../../core/services/planning.service';
import { IPlannedMeal } from '../../../../core/models/planning.model';

/**
 * Smart component: manages calendar state and API communication.
 * Delegates rendering to CalendarDayComponent.
 */
@Component({
  selector: 'app-calendar-view',
  standalone: true,
  imports: [CommonModule, CalendarDayComponent],
  templateUrl: './calendar-view.html',
  styleUrl: './calendar-view.scss'
})
export class CalendarViewComponent implements OnInit, OnDestroy {
  currentDate = new Date();
  calendarDays: Date[] = [];
  plannedMeals: IPlannedMeal[] = [];
  weekDayLabels = ['Lun', 'Mar', 'Mer', 'Jeu', 'Ven', 'Sam', 'Dim'];

  private _destroy$ = new Subject<void>();

  constructor(private readonly _planningService: PlanningService) {}

  ngOnInit(): void {
    this._planningService.plannedMeals$
      .pipe(takeUntil(this._destroy$))
      .subscribe(meals => this.plannedMeals = meals);

    this.BuildCalendar();
    this.LoadMeals();
  }

  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }

  get currentMonthLabel(): string {
    return this.currentDate.toLocaleDateString('fr-FR', { month: 'long', year: 'numeric' });
  }

  PreviousMonth(): void {
    this.currentDate = new Date(
      this.currentDate.getFullYear(),
      this.currentDate.getMonth() - 1,
      1
    );
    this.BuildCalendar();
    this.LoadMeals();
  }

  NextMonth(): void {
    this.currentDate = new Date(
      this.currentDate.getFullYear(),
      this.currentDate.getMonth() + 1,
      1
    );
    this.BuildCalendar();
    this.LoadMeals();
  }

  GetMealsForDay(date: Date): IPlannedMeal[] {
    const dateStr = date.toISOString().split('T')[0];
    return this.plannedMeals.filter(m => m.date.split('T')[0] === dateStr);
  }

  IsToday(date: Date): boolean {
    const today = new Date();
    return date.getDate() === today.getDate()
      && date.getMonth() === today.getMonth()
      && date.getFullYear() === today.getFullYear();
  }

  IsCurrentMonth(date: Date): boolean {
    return date.getMonth() === this.currentDate.getMonth();
  }

  OnRemoveMeal(mealId: number): void {
    this._planningService.RemovePlannedMeal(mealId)
      .pipe(takeUntil(this._destroy$))
      .subscribe();
  }

  OnDayClicked(date: Date): void {
    // Future: open meal planning dialog for this day
  }

  private BuildCalendar(): void {
    const year = this.currentDate.getFullYear();
    const month = this.currentDate.getMonth();

    const firstDay = new Date(year, month, 1);
    const lastDay = new Date(year, month + 1, 0);

    // Monday = 0, Sunday = 6 (ISO week)
    let startOffset = firstDay.getDay() - 1;
    if (startOffset < 0) startOffset = 6;

    const days: Date[] = [];

    // Days from previous month
    for (let i = startOffset - 1; i >= 0; i--) {
      days.push(new Date(year, month, -i));
    }

    // Days of current month
    for (let d = 1; d <= lastDay.getDate(); d++) {
      days.push(new Date(year, month, d));
    }

    // Fill remaining cells to complete the grid (6 rows x 7 days)
    const remaining = 42 - days.length;
    for (let i = 1; i <= remaining; i++) {
      days.push(new Date(year, month + 1, i));
    }

    this.calendarDays = days;
  }

  private LoadMeals(): void {
    const start = this.calendarDays[0];
    const end = this.calendarDays[this.calendarDays.length - 1];

    this._planningService.LoadPlannedMeals(start, end)
      .pipe(takeUntil(this._destroy$))
      .subscribe();
  }
}
