using System.Reflection.Metadata.Ecma335;
using FluentValidation;
using FluentValidation.AspNetCore;
using WEBAPPLICATION2.Middleware;
using WEBAPPLICATION2.Model.Repository;
using WEBAPPLICATION2.Validators;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddValidatorsFromAssemblyContaining<StudentValidator>();
builder.Services.AddFluentValidationAutoValidation();
var app = builder.Build();

app.MapGet("/", () => "Hello World!").AddEndpointFilter<First>();
var data = app.MapGroup("harshid");
data.MapGet("/", () => Results.Ok(new { message = "working apis" }));
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapPost("/getAlluser",async (Student cd,IValidator<Student> ccd) => { 
    var result = await ccd.ValidateAsync(cd);
    if (!result.IsValid)
    {
        return Results.BadRequest(result.ToDictionary());
    }
    
    return Results.Ok(cd); 
    });

app.Run();
