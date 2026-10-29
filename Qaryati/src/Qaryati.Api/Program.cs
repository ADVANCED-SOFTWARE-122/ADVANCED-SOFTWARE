using Qaryati.Application.Services.Classes;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Auth;
using Qaryati.Infrastructure;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Infrastructure.Sorting.Village.Classes;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Application.Population.Classes;
using Qaryati.Infrastructure.Identity;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddInfrastructure(builder.Configuration);

builder.Services.AddScoped<IVillageService, VillageService>();
builder.Services.AddScoped<IVillageNameService, VillageNameService>();
builder.Services.AddScoped<VillageSortStrategyResolver, VillageSortStrategyResolver>();
builder.Services.AddScoped<IPopulationRecordService, PopulationRecordService>();
builder.Services.AddScoped<IInformationSourceService, InformationSourceService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddJwtAuthentication(builder.Configuration);


var app = builder.Build();
await IdentitySeeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();
