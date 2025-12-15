using Microsoft.EntityFrameworkCore;
using ApiNotice.Data;
using ApiNotice.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Entity Framework
builder.Services.AddDbContext<NewsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Services
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<ICountryService, CountryService>();
builder.Services.AddScoped<IUserService, UserService>();

// CORS - UNA SOLA CONFIGURACIÓN
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod()
    );
});

// Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "News Management API",
        Version = "v1",
        Description = "API REST para la gestión de noticias"
    });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "News Management API V1");
        c.RoutePrefix = "swagger"; // Ahora Swagger estará en http://localhost:<puerto>/swagger
    });
}

// ❌ Comentado: app.UseHttpsRedirection(); 
// Dejamos solo HTTP para evitar el problema de redirect

// CORS
app.UseCors();

app.UseAuthorization();

// MapControllers
app.MapControllers();

app.Run();
