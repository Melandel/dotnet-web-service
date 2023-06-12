var builder = WebApplication.CreateBuilder(args);
builder.Services.AddCustomControllers();
builder.Services.AddCustomApiVersioningAndCustomOpenApi();

var app = builder.Build();

app.MapCustomOpenApi();

app.MapCustomScalarApiReference();

app.UseCustomRewriter();

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCustomControllers();

app.Run();
