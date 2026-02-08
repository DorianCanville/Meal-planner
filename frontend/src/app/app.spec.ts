import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { App } from './app';

describe('App', () => {
  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [App],
      providers: [provideHttpClient()]
    }).compileComponents();
  });

  it('should create the app', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app).toBeTruthy();
  });

  it('should default to recipes tab', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    expect(app.activeTab).toBe('recipes');
  });

  it('should switch tabs', () => {
    const fixture = TestBed.createComponent(App);
    const app = fixture.componentInstance;
    app.SetActiveTab('shopping');
    expect(app.activeTab).toBe('shopping');
  });
});
