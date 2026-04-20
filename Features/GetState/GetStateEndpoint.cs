namespace Oyun2048.Features.GetState;

public static class GetStateEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapGet("/state", Handle);
    }

    private static object Handle()
    {
        return GameState.Current.ToResponse();
    }
}