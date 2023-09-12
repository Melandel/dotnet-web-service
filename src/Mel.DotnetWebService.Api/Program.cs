using Mel.DotnetWebService.CrossCuttingConcerns.DataValidity.ConstrainedTypes.Runtime;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddConstrainedTypes();
builder.Services.AddCustomSerializationSettings();
builder.Services.AddCustomControllers();
builder.Services.AddCustomApiVersioningAndCustomOpenApi();
builder.Services.AddCustomExceptionHandlingCompliantWithRfc9457();

var app = builder.Build();

app.UseCustomExceptionHandlingCompliantWithRfc9457();

app.MapCustomOpenApi();

app.MapCustomScalarApiReference();

app.UseCustomRewriter();

app.UseHttpsRedirection();

app.UseAuthorization();

app.UseCustomControllers();

app.Run();
