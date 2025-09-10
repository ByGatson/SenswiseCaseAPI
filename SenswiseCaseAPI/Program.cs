using FluentValidation;
using Microsoft.EntityFrameworkCore;
using SenswiseCaseAPI.Domain.Features.Users.Commands.Create;
using SenswiseCaseAPI.Domain.Features.Users.Commands.Update;
using SenswiseCaseAPI.Domain.Validation.UserValidator;
using SenswiseCaseAPI.Infrastructure.Database.Context;
using SenswiseCaseAPI.Infrastructure.Database.Repositories;
using SenswiseCaseAPI.Infrastructure.Database.UnitOfWork;
using SenswiseCaseAPI.Infrastructure.ExceptionHandler;
using SenswiseCaseAPI.Infrastructure.Mapper.UserMapper;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<UserDbContext>(options => options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddAutoMapper(typeof(UserProfile));
builder.Services.AddScoped<IValidator<CreateUserCommand>, CreateUserCommandValidator>();
builder.Services.AddScoped<IValidator<UpdateUserCommand>, UpdateUserCommandValidator>();
builder.Services.AddMemoryCache();
var app = builder.Build();

app.UseMiddleware<ExceptionHandler>();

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
