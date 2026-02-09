import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, BehaviorSubject, tap, switchMap } from 'rxjs';
import { IPlannedMeal, ICreatePlannedMeal } from '../models/planning.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class PlanningService {
  private readonly _apiUrl = `${environment.apiUrl}/api/planning`;
  private readonly _plannedMeals$ = new BehaviorSubject<IPlannedMeal[]>([]);

  /** Observable stream of planned meals for the current view range */
  readonly plannedMeals$ = this._plannedMeals$.asObservable();

  constructor(private readonly _http: HttpClient) {}

  LoadPlannedMeals(start: Date, end: Date): Observable<IPlannedMeal[]> {
    const params = new HttpParams()
      .set('start', start.toISOString().split('T')[0])
      .set('end', end.toISOString().split('T')[0]);

    return this._http.get<IPlannedMeal[]>(this._apiUrl, { params }).pipe(
      tap(meals => this._plannedMeals$.next(meals))
    );
  }

  AddPlannedMeal(dto: ICreatePlannedMeal): Observable<IPlannedMeal> {
    return this._http.post<IPlannedMeal>(this._apiUrl, dto).pipe(
      tap(newMeal => {
        const current = this._plannedMeals$.value;
        this._plannedMeals$.next([...current, newMeal]);
      })
    );
  }

  RemovePlannedMeal(id: number): Observable<void> {
    return this._http.delete<void>(`${this._apiUrl}/${id}`).pipe(
      tap(() => {
        const current = this._plannedMeals$.value.filter(m => m.id !== id);
        this._plannedMeals$.next(current);
      })
    );
  }

  MovePlannedMeal(oldMealId: number, dto: ICreatePlannedMeal): Observable<IPlannedMeal> {
    return this.RemovePlannedMeal(oldMealId).pipe(
      switchMap(() => this.AddPlannedMeal(dto))
    );
  }
}
