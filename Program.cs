using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


var app = builder.Build();

app.MapGet("/", ()=> "Hello niga");

app.MapControllers();


app.Run();