using Microsoft.AspNetCore.Identity;
using StackOverflow.StackOverflow.Application;
using StackOverflow.StackOverflow.Application.Constants;
using StackOverflow.StackOverflow.Host;
using StackOverflow.StackOverflow.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHost(builder.Configuration);
builder.Services.AddApplication();



var app = builder.Build();


app.UseAuthentication();

app.UseAuthentication(); 

app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

using var scope = app.Services.CreateScope();
var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();

if (!await roleManager.RoleExistsAsync(Roles.User))
    await roleManager.CreateAsync(new IdentityRole<Guid>(Roles.User));

if (!await roleManager.RoleExistsAsync(Roles.Admin))
    await roleManager.CreateAsync(new IdentityRole<Guid>(Roles.Admin));

app.Run();

