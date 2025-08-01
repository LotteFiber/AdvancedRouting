var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.MapGet("/users/{userId}/posts/{slug}", (int userId, string slug) =>
{
  return $"User ID: {userId}, Post ID: {slug}";
});

app.MapGet("/products/{id:int:min(0)}", (int id) =>
{
  return $"Product: ID {id}";
});

app.MapGet("/report/{year?}", (int? year = 2016) =>
{
  return $"Report for year: {year}";
});

app.MapGet("/store/{category}/{productId:int?}/{*extraPath}", (string category, int? productId, string? extraPath, bool inStock = true) => { });


app.Run();