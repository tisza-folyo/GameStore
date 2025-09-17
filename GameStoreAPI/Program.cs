using GameStore.Api.Endpoints;
using GameStoreAPI.Data;
using GameStoreAPI.EndPoints;

var builder = WebApplication.CreateBuilder(args);

var connString = builder.Configuration.GetConnectionString("GameStore");
builder.Services.AddSqlite<GameStoreContext>(connString);

var app = builder.Build();

app.MapGameEndpoints();
app.MapGenresEndpoints();

await app.MigrateDbAsync();

app.Run();
