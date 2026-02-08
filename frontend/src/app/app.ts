import { Component } from '@angular/core';
import { CommonModule } from '@angular/common';
import { CalendarViewComponent } from './features/calendar/containers/calendar-view/calendar-view';
import { RecipesPanelComponent } from './features/recipes/containers/recipes-panel/recipes-panel';
import { ShoppingListPanelComponent } from './features/shopping-list/containers/shopping-list-panel/shopping-list-panel';

@Component({
  selector: 'app-root',
  standalone: true,
  imports: [
    CommonModule,
    CalendarViewComponent,
    RecipesPanelComponent,
    ShoppingListPanelComponent
  ],
  templateUrl: './app.html',
  styleUrl: './app.scss'
})
export class App {
  activeTab: 'recipes' | 'shopping' = 'recipes';

  SetActiveTab(tab: 'recipes' | 'shopping'): void {
    this.activeTab = tab;
  }
}
