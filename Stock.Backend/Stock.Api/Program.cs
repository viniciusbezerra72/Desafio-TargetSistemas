using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;
using Stock.Infrastructure;
using Stock.Domain.Abstractions;
using Stock.Application.Movements;
using Stock.Application.Products;
using Stock.Domain.Entities;

var builder = WebApplication.CreateBuilder(args);


var cs = builder.Configuration.GetConnectionString("DefaultConnection");


builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(cs));


builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IMovementRepository, MovementRepository>();
builder.Services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<AppDbContext>());


builder.Services.AddScoped<CreateMovementHandler>();
builder.Services.AddScoped<ReverseMovementHandler>();
builder.Services.AddScoped<ListMovementsHandler>();
builder.Services.AddScoped<ListProductsHandler>();

builder.Services.AddCors(opt =>
{
    opt.AddPolicy("ui", p => p
        .WithOrigins("http://localhost:4200") 
        .AllowAnyHeader()
        .AllowAnyMethod());
});

builder.Services.AddControllers()
    .AddJsonOptions(o =>
    {
        o.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();

    if (!await db.Products.AnyAsync())
    {
        var p101 = new Product(101, "Caneta Azul");
        p101.AddUnit("UN", 1);
        p101.AddUnit("CX", 6);

        var p102 = new Product(102, "Caderno 100fl");
        p102.AddUnit("UN", 1);

        var p103 = new Product(103, "Lápis HB");
        p103.AddUnit("UN", 1);
        p103.AddUnit("DZ", 12);

        await db.Products.AddRangeAsync(p101, p102, p103);
        await db.SaveChangesAsync();
    }
}

app.UseSwagger();
app.UseSwaggerUI();
app.UseHttpsRedirection();
app.UseCors("ui"); 
app.MapControllers();
app.Run();
