import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, Subject } from 'rxjs';
import { IRecipeSearchResult, IRecipeDetail } from '../models/recipe.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class RecipeService {
  private readonly _apiUrl = `${environment.apiUrl}/api/recipes`;
  private readonly _viewRecipe$ = new Subject<string>();

  readonly viewRecipe$ = this._viewRecipe$.asObservable();

  constructor(private readonly _http: HttpClient) {}

  SearchRecipes(query: string): Observable<IRecipeSearchResult[]> {
    const params = new HttpParams().set('query', query);
    return this._http.get<IRecipeSearchResult[]>(`${this._apiUrl}/search`, { params });
  }

  GetRecipeDetail(marmitonId: string): Observable<IRecipeDetail> {
    return this._http.get<IRecipeDetail>(`${this._apiUrl}/${marmitonId}`);
  }

  RequestViewRecipe(marmitonId: string): void {
    this._viewRecipe$.next(marmitonId);
  }
}
