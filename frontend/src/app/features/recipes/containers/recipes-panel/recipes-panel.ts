import { Component, OnDestroy, ChangeDetectionStrategy, ChangeDetectorRef } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { Subject, takeUntil, debounceTime, distinctUntilChanged, switchMap, of } from 'rxjs';

import { RecipeCardComponent } from '../../components/recipe-card/recipe-card';
import { RecipeDetailComponent } from '../../components/recipe-detail/recipe-detail';

import { RecipeService } from '../../../../core/services/recipe.service';
import { FavoriteService } from '../../../../core/services/favorite.service';
import { PlanningService } from '../../../../core/services/planning.service';

import { IRecipeSearchResult, IRecipeDetail } from '../../../../core/models/recipe.model';
import { ICreatePlannedMeal } from '../../../../core/models/planning.model';
import { IFavorite } from '../../../../core/models/favorite.model';

/**
 * Smart component: orchestrates recipe search, detail view,
 * favorites management, and meal planning.
 */
@Component({
  selector: 'app-recipes-panel',
  standalone: true,
  imports: [
    CommonModule,
    FormsModule,
    RecipeCardComponent,
    RecipeDetailComponent
  ],
  templateUrl: './recipes-panel.html',
  styleUrl: './recipes-panel.scss',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class RecipesPanelComponent implements OnDestroy {
  searchQuery = '';
  searchResults: IRecipeSearchResult[] = [];
  selectedRecipe: IRecipeDetail | null = null;
  favorites: IFavorite[] = [];
  isLoading = false;
  showFavoritesOnly = false;

  private _searchSubject$ = new Subject<string>();
  private _destroy$ = new Subject<void>();

  constructor(
    private readonly _recipeService: RecipeService,
    private readonly _favoriteService: FavoriteService,
    private readonly _planningService: PlanningService,
    private readonly _cdr: ChangeDetectorRef
  ) {
    this._favoriteService.favorites$
      .pipe(takeUntil(this._destroy$))
      .subscribe(favs => {
        this.favorites = favs;
        this._cdr.markForCheck();
      });

    this._favoriteService.LoadFavorites()
      .pipe(takeUntil(this._destroy$))
      .subscribe();

    // Listen for recipe view requests from calendar
    this._recipeService.viewRecipe$
      .pipe(takeUntil(this._destroy$))
      .subscribe(marmitonId => this.OnViewDetail(marmitonId));

    // Debounced search
    this._searchSubject$.pipe(
      debounceTime(400),
      distinctUntilChanged(),
      switchMap(query => {
        if (!query.trim()) return of([]);
        this.isLoading = true;
        this._cdr.markForCheck();
        return this._recipeService.SearchRecipes(query);
      }),
      takeUntil(this._destroy$)
    ).subscribe({
      next: results => {
        this.searchResults = results;
        this.isLoading = false;
        this._cdr.markForCheck();
      },
      error: () => {
        this.isLoading = false;
        this._cdr.markForCheck();
      }
    });
  }

  ngOnDestroy(): void {
    this._destroy$.next();
    this._destroy$.complete();
  }

  OnSearchChange(): void {
    this._searchSubject$.next(this.searchQuery);
  }

  OnViewDetail(marmitonId: string): void {
    this.isLoading = true;
    this._cdr.markForCheck();
    this._recipeService.GetRecipeDetail(marmitonId)
      .pipe(takeUntil(this._destroy$))
      .subscribe({
        next: recipe => {
          this.selectedRecipe = recipe;
          this.isLoading = false;
          this._cdr.markForCheck();
        },
        error: () => {
          this.isLoading = false;
          this._cdr.markForCheck();
        }
      });
  }

  OnGoBack(): void {
    this.selectedRecipe = null;
  }

  OnToggleFavorite(marmitonId: string): void {
    const isFav = this.favorites.some(f => f.recipeMarmitonId === marmitonId);

    if (isFav) {
      this._favoriteService.RemoveFavorite(marmitonId)
        .pipe(takeUntil(this._destroy$))
        .subscribe(() => this.UpdateFavoriteState(marmitonId, false));
    } else {
      this._favoriteService.AddFavorite(marmitonId)
        .pipe(takeUntil(this._destroy$))
        .subscribe(() => this.UpdateFavoriteState(marmitonId, true));
    }
  }

  OnAddToPlanning(dto: ICreatePlannedMeal): void {
    this._planningService.AddPlannedMeal(dto)
      .pipe(takeUntil(this._destroy$))
      .subscribe();
  }

  OnFavoriteDragStart(event: DragEvent, marmitonId: string): void {
    event.dataTransfer?.setData('text/plain', marmitonId);
    event.dataTransfer!.effectAllowed = 'copy';
  }

  ToggleFavoritesView(): void {
    this.showFavoritesOnly = !this.showFavoritesOnly;
  }

  private UpdateFavoriteState(marmitonId: string, isFavorite: boolean): void {
    // Update search results
    this.searchResults = this.searchResults.map(r =>
      r.marmitonId === marmitonId ? { ...r, isFavorite } : r
    );

    // Update detail view
    if (this.selectedRecipe?.marmitonId === marmitonId) {
      this.selectedRecipe = { ...this.selectedRecipe, isFavorite };
    }
  }
}
