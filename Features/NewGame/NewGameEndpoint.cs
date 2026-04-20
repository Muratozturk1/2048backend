namespace Oyun2048.Features.NewGame;

public static class NewGameEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/new", Handle);
    }

    private static object Handle()
    {
        GameState.Current.New();
        return GameState.Current.ToResponse();
    }
}