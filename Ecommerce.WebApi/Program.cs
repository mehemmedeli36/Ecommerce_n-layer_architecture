using Ecommerce.Application;
using Ecommerce.Application.Common;
using Ecommerce.Infrastructure;
using Ecommerce.Infrastructure.Persistence.PostgreSQL;
using Ecommerce.WebApi.Middlewares;
using Microsoft.AspNetCore.Localization;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastrucyureDI(builder.Configuration);
builder.Services.AddApplicationDI();
builder.Services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<PostgreDbContext>());


builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    string[] supportedCultures = ["az", "en"];

    options.SetDefaultCulture(supportedCultures[0])
           .AddSupportedCultures(supportedCultures)
           .AddSupportedUICultures(supportedCultures);

    options.RequestCultureProviders.Insert(0, new CustomRequestCultureProvider(context =>
    {
        if (!context.Request.Headers.TryGetValue("x-lang", out var userLangs) || string.IsNullOrEmpty(userLangs))
        {
            userLangs = "az";
        }

        var firstLang = userLangs.ToString().Split(',').FirstOrDefault();

        if (string.IsNullOrEmpty(firstLang))
        {
            firstLang = "az";
        }

        return Task.FromResult(new ProviderCultureResult(firstLang, firstLang))!;
    }));
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseMiddleware<ExceptionHandlingMiddleware>();

app.UseRequestLocalization();


app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
