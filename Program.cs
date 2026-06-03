using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using TodoApi.Data;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddDbContext<AppDbContext>(options =>
options.UseSqlServer (builder.Configuration.GetConnectionString("DefaultConnection")));

//Serviço CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AbertoReact", policy =>
            policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
    });


builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{ 
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Todo Api").WithTheme(ScalarTheme.DeepSpace);
    });

}

app.UseHttpsRedirection();
//Habilita o CORS
app.UseCors("AbertoReact");

app.UseAuthorization();

app.MapControllers();

app.Run();
