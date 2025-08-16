using CoffeeShop.Api.Processors;
using CoffeeShop.Api.Services;
using CoffeeShop.Core.Processors;
using CoffeeShop.Core.Repositories;
using CoffeeShop.Core.Validators;
using CoffeeShop.Infrastructure.Data;
using CoffeeShop.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Configures API controllers and Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Sets up SQLite database
builder.Services.AddDbContext<CoffeeShopDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Registers application services
builder.Services.AddScoped<IOrderRepository, OrderRepository>(); // Handles order data
builder.Services.AddScoped<IOrderValidator, OrderValidator>(); // Validates order payloads
builder.Services.AddScoped<IOrderProcessor, CoffeeOrderProcessor>(); // Processes orders
builder.Services.AddHostedService<OrderProcessingService>(); // Runs background order processing

// Enables CORS for Angular frontend (http://localhost:4200)
builder.Services.AddCors(options =>
{
    options.AddPolicy("AngularDev", cors =>
        cors.WithOrigins("http://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod());
});

var app = builder.Build();

// Configures HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Enables Swagger UI for testing
}

app.UseHttpsRedirection();

// Applies CORS policy before routing
app.UseCors("AngularDev");

app.UseAuthorization();

app.MapControllers(); // Maps API endpoints

// Creates the database if it doesn't exist
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<CoffeeShopDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

// Starts the application
app.Run();