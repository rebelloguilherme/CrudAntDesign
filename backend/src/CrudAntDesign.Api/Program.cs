using CrudAntDesign.Application.Interfaces;
using CrudAntDesign.Application.Services;
using CrudAntDesign.Application.Validators;
using CrudAntDesign.Infrastructure.Data;
using CrudAntDesign.Infrastructure.Repositories;
using FluentValidation;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' não configurada.");

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new() { Title = "CrudAntDesign API", Version = "v1" });
});

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

builder.Services.AddSingleton<IDbConnectionFactory>(_ => new DapperConnectionFactory(connectionString));

builder.Services.AddScoped<IProdutoEfRepository, ProdutoEfRepository>();
builder.Services.AddScoped<IProdutoDapperRepository, ProdutoDapperRepository>();

builder.Services.AddScoped<IProdutoEfService, ProdutoEfService>();
builder.Services.AddScoped<IProdutoDapperService, ProdutoDapperService>();

builder.Services.AddValidatorsFromAssemblyContaining<CriarProdutoDtoValidator>();

var frontendOrigin = builder.Configuration["Cors:AllowedOrigin"] ?? "http://localhost:5173";
builder.Services.AddCors(options =>
{
    options.AddPolicy("FrontendDev", policy =>
        policy.WithOrigins(frontendOrigin).AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        var exceptionFeature = context.Features.Get<IExceptionHandlerFeature>();
        if (exceptionFeature?.Error is ValidationException validationException)
        {
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            context.Response.ContentType = "application/json";
            var erros = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());
            await context.Response.WriteAsJsonAsync(new { errors = erros });
            return;
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
    });
});

app.UseCors("FrontendDev");

app.UseAuthorization();

app.MapControllers();

app.Run();
