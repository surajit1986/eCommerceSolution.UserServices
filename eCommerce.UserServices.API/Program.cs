using AutoMapper;
using eCommerce.UserServices.API.Middleware;
using eCommerce.UserServices.Core;
using eCommerce.UserServices.Core.Mapper;
using eCommerce.UserServices.Infrastruture;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;
using Microsoft.OpenApi;
using Swashbuckle.AspNetCore;
using Swashbuckle.AspNetCore.SwaggerGen;

var builder = WebApplication.CreateBuilder(args);

//Add dependencies
builder.Services.AddCore();
builder.Services.AddInfrasture();

//Add Fluent validation
builder.Services.AddFluentValidationAutoValidation();

//Add Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "eCommerce User Service API",
        Description = "API for managing user authentication and registration in the eCommerce application."
    });
});


//Add CORS to allow cross-origin requests (you can customize the policy as needed)
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(builder =>
    {
        builder.WithOrigins("https://localhost:4200/")
               .AllowAnyMethod()
               .AllowAnyHeader();
    });
});


//Add controllers
builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddAutoMapper(cfg => { }, typeof(AuthResponseMappingProfile).Assembly);


var app = builder.Build();

//add exception middleware
app.UseExceptionHandlingMiddleware();

//add routing
app.UseRouting();

//add Swagger
app.UseSwagger();
app.UseSwaggerUI(options =>
{
    options.SwaggerEndpoint("/swagger/v1/swagger.json", "eCommerce User Service API V1");
    options.RoutePrefix = string.Empty; // Set Swagger UI at the app's root
});

//use auth
app.UseAuthentication();
app.UseAuthorization();

//use controller route
app.MapControllers();

app.Run();
