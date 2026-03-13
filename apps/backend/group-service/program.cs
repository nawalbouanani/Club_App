using Microsoft.EntityFrameworkCore;
using GroupService.Data;
using GroupService.Domain.Interfaces;
using GroupService.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

// Base de datos
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// Repositorios — binding interfaces con implementaciones
builder.Services.AddScoped<IGroupRepository, EfGroupRepository>();
builder.Services.AddScoped<IMemberRepository, EfMemberRepository>();
builder.Services.AddScoped<IGoalRepository, EfGoalRepository>();
builder.Services.AddScoped<IProgressRepository, EfProgressRepository>();
builder.Services.AddScoped<IMessageRepository, EfMessageRepository>();

// Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();
app.Run();