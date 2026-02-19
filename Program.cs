using MinhaApi.Data;
using MinhaApi.Routes;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddScoped<PersonContext>();
var app = builder.Build();


app.UseHttpsRedirection();

app.MapApiRoutes();
 
app.UseSwagger();
app.UseSwaggerUI();

app.Run();

