using Microsoft.EntityFrameworkCore;
using MealPlanner.Api.BLL.Interfaces;
using MealPlanner.Api.BLL.Services;
using MealPlanner.Api.DAL.Context;
using MealPlanner.Api.DAL.Interfaces;
using MealPlanner.Api.DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);

// --- Database ---
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=mealplanner.db"));

// --- DAL ---
builder.Services.AddScoped<IRecipeRepository, RecipeRepository>();
builder.Services.AddScoped<IPlannedMealRepository, PlannedMealRepository>();
builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();

// --- BLL ---
builder.Services.AddHttpClient<IRecipeScrapingService, RecipeScrapingService>(client =>
{
    client.DefaultRequestHeaders.Add("User-Agent",
        "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36");
    client.DefaultRequestHeaders.Add("Accept-Language", "fr-FR,fr;q=0.9");
});
builder.Services.AddScoped<IPlanningService, PlanningService>();
builder.Services.AddScoped<IShoppingListService, ShoppingListService>();
builder.Services.AddScoped<IFavoriteService, FavoriteService>();

// --- API ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- CORS for Angular frontend ---
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// --- Ensure database is created ---
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// --- Middleware pipeline ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAngular");
app.MapControllers();

app.Run();

// Make Program accessible for integration tests
public partial class Program { }
