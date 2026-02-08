import { Injectable } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { IShoppingListItem } from '../models/shopping-list.model';
import { environment } from '../../../environments/environment';

@Injectable({ providedIn: 'root' })
export class ShoppingListService {
  private readonly _apiUrl = `${environment.apiUrl}/api/shopping-list`;

  constructor(private readonly _http: HttpClient) {}

  GenerateShoppingList(start: Date, end: Date): Observable<IShoppingListItem[]> {
    const params = new HttpParams()
      .set('start', start.toISOString().split('T')[0])
      .set('end', end.toISOString().split('T')[0]);

    return this._http.get<IShoppingListItem[]>(this._apiUrl, { params });
  }
}
