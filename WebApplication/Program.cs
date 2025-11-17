using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.Use(async (context, next) =>
{
    --
    await next();
});

//middleware koji se izvrsava pre ili nakon pozivanja neke rute
app.Use(async (context, next) =>
{
    if (context.Request.Path.ToString().Contains("error"))
    {
        context.Response.StatusCode = 404;
    }
      await next();
});

//kao rute u php
app.MapGet("/", () => { 
    return "Hello World!"; 
});

app.Run();

//reference type samo za atribute sa ugradjenim == and to string. immutable je.
record Login(string Username, string Password);
