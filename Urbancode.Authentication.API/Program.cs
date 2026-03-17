using Microsoft.AspNetCore.Identity;
using NLog.Extensions.Logging;
using NLog;
using Urbancode.Authentication.API.Services;
using Urbancode.Authentication.API.Repositories;
using Urbancode.Authentication.API.DBContexts;
using Urbancode.Authentication.Models.DomainModels;

var builder = WebApplication.CreateBuilder(args);

//Set up logging
var logger = LogManager.Setup().LoadConfigurationFromSection(builder.Configuration).GetCurrentClassLogger();
builder.Logging.ClearProviders();
builder.Logging.SetMinimumLevel(Microsoft.Extensions.Logging.LogLevel.Debug);
builder.Logging.AddNLog();
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

try
{
    // Utilities
    builder.Services.AddScoped<IPasswordHasher<Credentials>, PasswordHasher<Credentials>>();

    // DB Contexts
    builder.Services.AddScoped<IAuthDBContext, AuthDBContext>();

    // Repositories
    builder.Services.AddScoped<IBlacklistedTokenRepository, BlacklistedTokenRepository>();
    builder.Services.AddScoped<IInvitationRepository, InvitationRepository>();
    builder.Services.AddScoped<ICredentialsRepository, CredentialsRepository>();
    builder.Services.AddScoped<IOTPKeysRepository, OTPKeysRepository>();

    // Services
    builder.Services.AddScoped<IInvitationService, InvitationService>();
    builder.Services.AddScoped<ICredentialsService, CredentialsService>();
    builder.Services.AddScoped<IOTPService, OTPService>();
    builder.Services.AddScoped<ITokenService, TokenService>();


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

    app.UseHttpsRedirection();

    app.UseAuthorization();

    app.UsePathBase("/auth/api");

    app.MapControllers();

    app.Run();
    logger.Log(NLog.LogLevel.Info, "Service started.");
}
catch (Exception ex)
{
    logger.Log(NLog.LogLevel.Fatal, ex);
    throw;
}

