import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';
import { IShoppingListItem } from '../../../../core/models/shopping-list.model';

/**
 * Dumb component: displays a single shopping list item.
 */
@Component({
  selector: 'app-shopping-list-item',
  standalone: true,
  imports: [CommonModule],
  templateUrl: './shopping-list-item.html',
  styleUrl: './shopping-list-item.scss'
})
export class ShoppingListItemComponent {
  @Input({ required: true }) item!: IShoppingListItem;
  isChecked = false;

  ToggleCheck(): void {
    this.isChecked = !this.isChecked;
  }
}
