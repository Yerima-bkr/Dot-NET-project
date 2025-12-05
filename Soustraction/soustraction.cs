var construction = WebApplication.CreateBuilder(args);
var execution = construction.Build();

execution.MapGet("/soustraction", (int a, int b) => {
return new { Résultat = a - b };
});

execution.Run();
