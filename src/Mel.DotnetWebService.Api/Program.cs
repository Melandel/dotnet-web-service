var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddCustomOpenApi();

var app = builder.Build();

app.MapOpenApi();

app.MapCustomScalarApiReference();

app.UseCustomRewriter();

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
