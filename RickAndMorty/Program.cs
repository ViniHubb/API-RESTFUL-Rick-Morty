using RickAndMorty.Dependencies;

WebApplicationBuilder builder = WebApplication.CreateBuilder();

Dependence dependencies = new();
builder = dependencies.BuilderConstruction(builder, args);

var app = builder.Build();

app.UseHttpsRedirection();

app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/", context =>
{
    context.Response.Redirect("/index.html");
    return Task.CompletedTask;
});

app.MapControllers();

app.Run();

public partial class Program { }