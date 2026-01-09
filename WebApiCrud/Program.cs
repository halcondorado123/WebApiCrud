using Microsoft.Extensions.DependencyInjection;
using WebApiCrud.Application.DTO.DTO;
using WebApiCrud.Application.DTO.ViewModel;
using WebApiCrud.Application.Interface;
using WebApiCrud.Controllers.Products;
using WebApiCrud.Domain.Core;
using WebApiCrud.Domain.Entities.Models;
using WebApiCrud.Domain.Interface;
using WebApiCrud.Middlewares;
using WebApiCrud.Persistence.Data;
using WebApiCrud.Persistence.Interface;
using WebApiCrud.Persistence.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddScoped<AppDbContext>();


builder.Services.AddAutoMapper(typeof(MappingsProfile));


builder.Services.AddScoped<
    IAppService<CreateProductDTO, UpdateProductDTO, ResponseProductDetailVM>,
    AppService<ProductDetailME, CreateProductDTO, UpdateProductDTO, ResponseProductDetailVM>
>();
builder.Services.AddScoped(typeof(IEntityDomain<>), typeof(EntityDomain<>));

builder.Services.AddScoped(typeof(IReadRepository<>), typeof(ReadRepository<>));
builder.Services.AddScoped(typeof(IWriteRepository<>), typeof(WriteRepository<>));


builder.Services
    .AddControllers()
    .AddApplicationPart(typeof(ProductController).Assembly);

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ExceptionMiddleware>();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
