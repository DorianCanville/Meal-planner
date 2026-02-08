import { Injectable } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Observable, BehaviorSubject, tap } from 'rxjs';
import { IFavorite } from '../models/favorite.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class FavoriteService {
  private readonly _apiUrl = `${environment.apiUrl}/api/favorites`;
  private readonly _favorites$ = new BehaviorSubject<IFavorite[]>([]);

  /** Observable stream of user favorites */
  readonly favorites$ = this._favorites$.asObservable();

  constructor(private readonly _http: HttpClient) {}

  LoadFavorites(): Observable<IFavorite[]> {
    return this._http.get<IFavorite[]>(this._apiUrl).pipe(
      tap(favorites => this._favorites$.next(favorites))
    );
  }

  AddFavorite(marmitonId: string): Observable<IFavorite> {
    return this._http.post<IFavorite>(`${this._apiUrl}/${marmitonId}`, null).pipe(
      tap(newFav => {
        const current = this._favorites$.value;
        this._favorites$.next([...current, newFav]);
      })
    );
  }

  RemoveFavorite(marmitonId: string): Observable<void> {
    return this._http.delete<void>(`${this._apiUrl}/${marmitonId}`).pipe(
      tap(() => {
        const current = this._favorites$.value.filter(
          f => f.recipeMarmitonId !== marmitonId
        );
        this._favorites$.next(current);
      })
    );
  }
}
