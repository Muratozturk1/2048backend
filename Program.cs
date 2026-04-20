using Oyun2048.Features.NewGame;
using Oyun2048.Features.Move;
using Oyun2048.Features.GetState;

var builder = WebApplication.CreateBuilder(args);

// CORS: gelistirme icin her yere acik
builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();

app.UseCors();

// Her feature kendi endpoint'ini map'liyor
NewGameEndpoint.Map(app);
MoveEndpoint.Map(app);
GetStateEndpoint.Map(app);

app.Run();