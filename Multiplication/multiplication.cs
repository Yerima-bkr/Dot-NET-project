var construction = WebApplication.CreateBuilder(args);
var execution = construction.Build();

execution.MapGet("/multiplication", (int a, int b) => {
   return new { Resultat = a * b };
});


execution.Run();
