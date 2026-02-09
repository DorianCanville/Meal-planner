import { Component, OnInit, OnDestroy, ChangeDetectionStrategy, ChangeDetectorRef, HostListener } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subject, takeUntil } from 'rxjs';
import { CalendarDayComponent } from '../../components/calendar-day/calendar-day';
import { PlanningService } from '../../../../core/services/planning.service';
import { RecipeService } from '../../../../core/services/recipe.service';
import { IPlannedMeal } from '../../../../core/models/planning.model';

@Component({
  selector: 'app-calendar-view',
  standalone: true,
  imports: [CommonModule, CalendarDayComponent],
  templateUrl: './calendar-view.html',
  styleUrl: './calendar-view.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class CalendarViewComponent implements OnInit, OnDestroy {
  currentDate = new Date();
  calendarDays: Date[] = [];
  mealsMap: Map<string, IPlannedMeal[]> = new Map();
  weekDayLabels = ['Lun', 'Mar', 'Mer', 'Jeu', 'Ven', 'Sam', 'Dim'];
  isDragging = false;

  private _plannedMeals: IPlannedMeal[] = [];
  private _destroy$ = new Subject<void>();

  constructor(
    private readonly _planningService: PlanningService,
    private readonly _recipeService: RecipeService,
    private readonly _cdr: ChangeDetectorRef
  ) {}

  ngOnInit(): void {
    this._planningService.plannedMeals$
      .pipe(takeUntil(this._destroy$))
      .subscribe(meals => {
        this._plannedMeals = meals;
        this.BuildMealsMap();
        this._cdr.markForCheck();
      });

    this.BuildCalendar();
    this.LoadMeals();
  }

  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }

  @HostListener('window:dragstart')
  OnGlobalDragStart(): void {
    this.isDragging = true;
    this._cdr.markForCheck();
  }

  @HostListener('window:dragend')
  OnGlobalDragEnd(): void {
    this.isDragging = false;
    this._cdr.markForCheck();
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

  GoToToday(): void {
    this.currentDate = new Date();
    this.BuildCalendar();
    this.LoadMeals();
  }

  GetMealsForDay(date: Date): IPlannedMeal[] {
    const key = `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, '0')}-${String(date.getDate()).padStart(2, '0')}`;
    return this.mealsMap.get(key) ?? [];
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

  OnMealClicked(marmitonId: string): void {
    this._recipeService.RequestViewRecipe(marmitonId);
  }

  OnMealDropped(event: { date: Date; mealType: string; marmitonId: string; existingMealId?: number }): void {
    const dateStr = `${event.date.getFullYear()}-${String(event.date.getMonth() + 1).padStart(2, '0')}-${String(event.date.getDate()).padStart(2, '0')}`;
    const dto = { date: dateStr, mealType: event.mealType, marmitonId: event.marmitonId };

    if (event.existingMealId) {
      this._planningService.MovePlannedMeal(event.existingMealId, dto)
        .pipe(takeUntil(this._destroy$))
        .subscribe();
    } else {
      this._planningService.AddPlannedMeal(dto)
        .pipe(takeUntil(this._destroy$))
        .subscribe();
    }
  }

  private BuildMealsMap(): void {
    const map = new Map<string, IPlannedMeal[]>();
    for (const meal of this._plannedMeals) {
      const key = meal.date.split('T')[0];
      const existing = map.get(key);
      if (existing) {
        existing.push(meal);
      } else {
        map.set(key, [meal]);
      }
    }
    this.mealsMap = map;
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
