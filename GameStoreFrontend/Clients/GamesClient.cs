
using GameStoreFrontend.Models;

namespace GameStoreFrontend.Clients;

public class GamesClient(HttpClient httpClient)
{
    public async Task<GameSummary[]> GetGamesAsync() => await httpClient.GetFromJsonAsync<GameSummary[]>("games") ?? [];

    public async Task AddGameAsync(GameDetails game) => await httpClient.PostAsJsonAsync("games", game);

    public async Task<GameDetails> GetGameAsync(int id) => await httpClient.GetFromJsonAsync<GameDetails>($"games/{id}") ?? throw new Exception("Could not find game");

    public async Task UpdateGameAsync(GameDetails updategame) => await httpClient.PutAsJsonAsync($"games/{updategame.Id}", updategame);

    public async Task DeleteGameAsync(int id) => await httpClient.DeleteAsync($"games/{id}");

}
