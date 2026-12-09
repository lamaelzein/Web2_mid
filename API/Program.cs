using BLL.Interfaces;
using BLL.Services;
using DAL.Interfaces;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using UMS.BLL.Mapping;

using UMS.DAL.Data;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddProblemDetails();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString(
            "DefaultConnection")));

builder.Services.AddAutoMapper(
    cfg => { }, typeof(MappingProfile));

builder.Services.AddScoped<
    IRegistrationRepository,
    RegistrationRepository>();

builder.Services.AddScoped<
    IRegistrationService,
    RegistrationService>();
var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment() ||
    app.Environment.IsStaging())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.MapControllers();

app.Run();