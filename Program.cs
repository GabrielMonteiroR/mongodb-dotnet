using MongoDB.Driver;
using MongoExample.Repositories;

var builder = WebApplication.CreateBuilder(args);

//Carregar config do mongo do appsettings
var mongoSettings = builder.Configuration.GetSection("MongoDbSettings");

//Registrar o MongoClient em modo Singleton
builder.Services.AddSingleton<IMongoClient>(sp => 
{
    return new MongoClient(mongoSettings["ConnectionString"]);
});

//Registrar o mongodb como scoped
builder.Services.AddScoped(sp => 
{
    var client = sp.GetRequiredService<IMongoClient>();
    return client.GetDatabase(mongoSettings["DatabaseName"]);
});

//Repositories
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();
