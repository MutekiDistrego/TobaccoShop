using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;
using TobaccoShopPaymant.BLL.Mapping;
using TobaccoShopPaymant.BLL.Services;
using TobaccoShopPaymant.DAL.Data;
using TobaccoShopPaymant.DAL.Interfaces;
using TobaccoShopPaymant.DAL.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<IClientRepository, ClientRepository>();
builder.Services.AddSingleton<IOrderRepository, OrderRepository>();
builder.Services.AddSingleton<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddSingleton<IOrderPaymentRepository, OrderPaymentRepository>();

builder.Services.AddAutoMapper(typeof(MappingProfile));

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IPaymentService, PaymentService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "Tobacco Shop Payment API",
        Version = "v1",
        Description = "API для управління клієнтами, замовленнями та платежами у Tobacco Shop"
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Tobacco Shop Payment API v1");
        c.RoutePrefix = string.Empty;
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();