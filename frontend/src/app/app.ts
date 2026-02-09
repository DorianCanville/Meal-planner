import { Component, OnInit, OnDestroy } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Subject, takeUntil } from 'rxjs';
import { CalendarViewComponent } from './features/calendar/containers/calendar-view/calendar-view';
import { RecipesPanelComponent } from './features/recipes/containers/recipes-panel/recipes-panel';
import { ShoppingListPanelComponent } from './features/shopping-list/containers/shopping-list-panel/shopping-list-panel';
import { ThemeService } from './core/services/theme.service';
import { RecipeService } from './core/services/recipe.service';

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
export class App implements OnInit, OnDestroy {
  activeTab: 'recipes' | 'shopping' = 'recipes';

  private _destroy$ = new Subject<void>();

  constructor(
    public themeService: ThemeService,
    private readonly _recipeService: RecipeService
  ) {}

  ngOnInit(): void {
    this._recipeService.viewRecipe$
      .pipe(takeUntil(this._destroy$))
      .subscribe(() => this.activeTab = 'recipes');
  }

  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }

  SetActiveTab(tab: 'recipes' | 'shopping'): void {
    this.activeTab = tab;
  }

  ToggleTheme(): void {
    this.themeService.ToggleTheme();
  }
}
