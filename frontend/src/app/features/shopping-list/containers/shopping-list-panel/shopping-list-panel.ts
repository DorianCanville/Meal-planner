import { Component, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil } from 'rxjs';

import { ShoppingListItemComponent } from '../../components/shopping-list-item/shopping-list-item';
import { ShoppingListService } from '../../../../core/services/shopping-list.service';
import { IShoppingListItem } from '../../../../core/models/shopping-list.model';

/**
 * Smart component: manages shopping list generation via date range selection.
 */
@Component({
  selector: 'app-shopping-list-panel',
  standalone: true,
  imports: [CommonModule, FormsModule, ShoppingListItemComponent],
  templateUrl: './shopping-list-panel.html',
  styleUrl: './shopping-list-panel.scss'
})
export class ShoppingListPanelComponent implements OnDestroy {
  startDate = new Date().toISOString().split('T')[0];
  endDate = new Date(Date.now() + 7 * 24 * 60 * 60 * 1000).toISOString().split('T')[0];
  shoppingItems: IShoppingListItem[] = [];
  isLoading = false;
  hasGenerated = false;

  private _destroy$ = new Subject<void>();

  constructor(private readonly _shoppingListService: ShoppingListService) {}

  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }

  GenerateList(): void {
    this.isLoading = true;
    this.hasGenerated = false;

    const start = new Date(this.startDate);
    const end = new Date(this.endDate);

    this._shoppingListService.GenerateShoppingList(start, end)
      .pipe(takeUntil(this._destroy$))
      .subscribe({
        next: items => {
          this.shoppingItems = items;
          this.isLoading = false;
          this.hasGenerated = true;
        },
        error: () => {
          this.isLoading = false;
          this.hasGenerated = true;
        }
      });
  }

  get totalItems(): number {
    return this.shoppingItems.length;
  }
}
