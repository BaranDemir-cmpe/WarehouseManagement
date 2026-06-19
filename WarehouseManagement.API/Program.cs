using Microsoft.EntityFrameworkCore;
using Warehouse.Entity.Context;
using Warehouse.Manager.ManagerInterfaces;
using Warehouse.Manager.Managers;
using Warehouse.Manager.Pipeline;
using Warehouse.Manager.Pipeline.Steps;
using Warehouse.Repository.Interfaces;
using Warehouse.Repository.Repositories;
using WarehouseManagement.API.Middlewares;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddTransient<GlobalExceptionMiddleware>();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"));
});



builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductManager, ProductManager>();
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddAutoMapper(typeof(Program));
builder.Services.AddScoped<ProductPipeline>();
builder.Services.AddScoped<IProductPipelineStep, NameFilterStep>();
builder.Services.AddScoped<IProductPipelineStep, PriceFilterStep>();

builder.Services.AddScoped<IStockMovementRepository, StockMovementRepository>();
builder.Services.AddScoped<IStockMovementManager, StockMovementManager>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseMiddleware<GlobalExceptionMiddleware>();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
