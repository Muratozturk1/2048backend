namespace Oyun2048.Features.Move;

public static class MoveEndpoint
{
    public static void Map(WebApplication app)
    {
        app.MapPost("/move/{direction}", Handle);
    }

    private static IResult Handle(string direction)
    {
        string dir = direction.ToLower();
        if (dir != "left" && dir != "right" && dir != "up" && dir != "down")
        {
            return Results.BadRequest(new { error = "Gecersiz yon" });
        }

        GameState.Current.Move(dir);
        return Results.Ok(GameState.Current.ToResponse());
    }
}