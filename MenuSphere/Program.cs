
using MenuSphere.Domain;
using MenuSphere.Infrastructure;
using MenuSphere.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

//DbContext
builder.Services.AddDbContext<MenuSphereDbContext>(ServiceLifetime.Scoped);

builder.Services.AddScoped<IRepository<Category>, CategoryRepository>();
builder.Services.AddScoped<IRepository<MenuItem>, MenuItemRpository>();
builder.Services.AddScoped<IRepository<Order>, OrderRepository>();  
builder.Services.AddScoped<IRepository<User>, UserRepository>();
builder.Services.AddScoped<IRepository<Table>, TableRepository>();
builder.Services.AddScoped<IRepository<OrderItem>, OrderItemRepository>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

using (var Scope = app.Services.CreateScope())
{
    var context = Scope.ServiceProvider.GetRequiredService<MenuSphereDbContext>();
    MenuSphereDbContext.CreateInitialDatabase(context);
}

app.Run();
