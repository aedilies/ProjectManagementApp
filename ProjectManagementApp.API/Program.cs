using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;
using ProjectManagementApp.BLL;
using ProjectManagementApp.BLL.Interfaces;
using ProjectManagementApp.BLL.Services;
using ProjectManagementApp.DAL;
using ProjectManagementApp.DAL.Interfaces;
using ProjectManagementApp.DAL.Repositories;
using System.Text.Json;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// JSON serializer configuration
builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
        options.JsonSerializerOptions.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.PropertyNameCaseInsensitive = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Project Management API",
        Version = "v1",
        Description = "API для управления проектами"
    });
});

// Configure SQLite
builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"));
    options.EnableSensitiveDataLogging(); // Для отладки
});

builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
builder.Services.AddScoped<IProjectRepository, ProjectRepository>();
builder.Services.AddScoped<IProjectService, ProjectService>();
builder.Services.AddScoped<IFileStorageService, LocalFileStorageService>();

// AutoMapper
builder.Services.AddAutoMapper(typeof(MappingProfile));

// CORS policy for the frontend - ИСПРАВЛЕНО
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "https://localhost:3000",
                "http://localhost:5173", // Vite
                "http://localhost:8080") // Vue CLI
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .WithExposedHeaders("Content-Disposition");
    });
});

var app = builder.Build();

// Configure pipeline
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Project Management API v1");
        c.RoutePrefix = "swagger";
        c.DisplayRequestDuration();
    });
}

app.UseHttpsRedirection();

// ВАЖНО: UseCors должен быть ДО UseAuthorization и MapControllers
app.UseCors("AllowFrontend");

app.UseAuthorization();
app.MapControllers();

// Test endpoint for checking CORS
app.MapGet("/api/test-cors", () =>
    Results.Ok(new
    {
        message = "CORS работает!",
        timestamp = DateTime.Now,
        corsEnabled = true,
        allowedOrigins = new[] { "http://localhost:3000", "https://localhost:3000" }
    }))
    .WithName("TestCORS");

// Create database
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    try
    {
        dbContext.Database.EnsureCreated();
        Console.WriteLine("База данных создана/проверена.");

        // Seed test data if empty
        if (!dbContext.Employees.Any())
        {
            var employees = new[]
            {
                new ProjectManagementApp.DAL.Entities.Employee
                {
                    FirstName = "Иван",
                    LastName = "Иванов",
                    MiddleName = "Иванович",
                    Email = "ivanov@company.com"
                },
                new ProjectManagementApp.DAL.Entities.Employee
                {
                    FirstName = "Петр",
                    LastName = "Петров",
                    MiddleName = "Петрович",
                    Email = "petrov@company.com"
                },
                new ProjectManagementApp.DAL.Entities.Employee
                {
                    FirstName = "Мария",
                    LastName = "Сидорова",
                    Email = "sidorova@company.com"
                },
                new ProjectManagementApp.DAL.Entities.Employee
                {
                    FirstName = "Алексей",
                    LastName = "Смирнов",
                    Email = "smirnov@company.com"
                },
                new ProjectManagementApp.DAL.Entities.Employee
                {
                    FirstName = "Елена",
                    LastName = "Кузнецова",
                    Email = "kuznetsova@company.com"
                }
            };

            dbContext.Employees.AddRange(employees);
            await dbContext.SaveChangesAsync();
            Console.WriteLine("Добавлены тестовые сотрудники");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Ошибка инициализации БД: {ex.Message}");
    }
}

Console.WriteLine("Приложение запущено!");
Console.WriteLine("API доступен на: http://localhost:5192");
Console.WriteLine("Swagger: http://localhost:5192/swagger");
Console.WriteLine("CORS настроен для фронтенда на порту 3000");

app.Run();