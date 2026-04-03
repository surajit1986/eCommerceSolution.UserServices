using AutoMapper;
using eCommerce.UserServices.API.Middleware;
using eCommerce.UserServices.Core;
using eCommerce.UserServices.Core.Mapper;
using eCommerce.UserServices.Infrastruture;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

//Add dependencies
builder.Services.AddCore();
builder.Services.AddInfrasture();
builder.Services.AddFluentValidationAutoValidation();


//Add controllers
builder.Services.AddControllers().AddJsonOptions(options => options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));
builder.Services.AddAutoMapper(cfg => { }, typeof(AuthResponseMappingProfile).Assembly);


var app = builder.Build();

//add exception middleware
app.UseExceptionHandlingMiddleware();

//add routing
app.UseRouting();

//use auth
app.UseAuthentication();
app.UseAuthorization();

//use controller route
app.MapControllers();

app.Run();
