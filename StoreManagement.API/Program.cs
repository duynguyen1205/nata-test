using EnvyEnglish.API.Extensions;
using Microsoft.EntityFrameworkCore;
using StoreManagement.API.Behaviors;
using StoreManagement.API.Extensions;
using StoreManagement.API.Middlewares;
using StoreManagement.REPOSITORY;
using StoreManagement.REPOSITORY.Abstractions;
using StoreManagement.SERVICE.Abstractions.IAuthServices;
using StoreManagement.SERVICE.Abstractions.IForestRegionsServices;
using StoreManagement.SERVICE.Abstractions.IJwtServices;
using StoreManagement.SERVICE.Abstractions.IMaterialTypesServices;
using StoreManagement.SERVICE.Abstractions.IPasswordHasherServices;
using StoreManagement.SERVICE.Services.AuthServices;
using StoreManagement.SERVICE.Services.ForestRegionsServices;
using StoreManagement.SERVICE.Services.JwtServices;
using StoreManagement.SERVICE.Services.MaterialTypesServices;
using StoreManagement.SERVICE.Services.PasswordHasherSerivecs;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddLogging(options =>
{
    options.AddConsole();
    options.AddDebug();
});

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>();
builder.Services
    .AddTransient(typeof(IBaseRepository<,>), typeof(BaseRepository<,>))
    .AddTransient<IJwtServices, JwtServices>()
    .AddTransient<GlobalExceptionHandlingMiddleware>()
    .AddTransient<IPasswordHasherServices, PasswordHasherService>()
    .AddTransient<IGlobalTransactionsBehaviors, GlobalTransactionsBehaviors>()
    .AddTransient<IAuthServices, AuthServices>()
    .AddTransient<IForestRegionsServices, ForestRegionsServices>()
    .AddTransient<IMaterialTypesServices, MaterialTypesServices>();


builder.Services.AddJwtServices(builder.Configuration);

builder.Services.AddSwaggerServices();

builder.Services.AddCors(o => o.AddPolicy("CorsPolicy", corsPolicyBuilder =>
{
    corsPolicyBuilder.AllowAnyOrigin()
        .AllowAnyMethod()
        .AllowAnyHeader();
}));


var app = builder.Build();

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate(); // Apply pending migrations automatically
}

// app.UseMiddleware<GlobalTransactionsMiddleware>();

// if (app.Environment.IsDevelopment())
// {
//    
// }
app.UseCors("CorsPolicy");

app.UseSwagger();
app.UseSwaggerApi();

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();