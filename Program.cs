using Asp.net_with_Angular.Data;
using Asp.net_with_Angular.Reposetry;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("QA_Context")));

builder.Services.AddControllers();

// Register OpenAPI spec generation
builder.Services.AddOpenApi();

// Also register Swashbuckle’s Swagger generator & endpoints
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<ProductReposetry>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    // Use the Swagger UI
    app.UseSwagger();
    app.UseSwaggerUI();

    // Also map the OpenAPI JSON endpoint
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.UseCors(policy=> policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
app.MapControllers();
app.Run();
