using eComm.Catalog.API.Domain.Interfaces;
using eComm.Catalog.API.Domain.Models;
using eComm.Catalog.API.Infrastructure;
using eComm.Catalog.API.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

string connString = builder.Configuration.GetConnectionString("CatDbConn");
builder.Services.AddDbContext<CatalogDBContext>(options => options.UseSqlServer(connString));  
builder.Services.AddScoped<IGenericRepository<Product>,GenericRepository<Product>>();
builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();

app.MapControllers();

app.Run();
