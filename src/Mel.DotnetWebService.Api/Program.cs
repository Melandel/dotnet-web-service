using Mel.DotnetWebService.Api.CrossContextConcerns.Configurability;
using Mel.DotnetWebService.CrossCuttingConcerns.Configurability;
using Mel.DotnetWebService.CrossCuttingConcerns.Configurability.ConfigurationKeyFiltering;
using Mel.DotnetWebService.CrossCuttingConcerns.DataValidity.ConstrainedTypes.Runtime;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddConstrainedTypes();

if (!builder.Configuration.HasAlreadyBeenFullyResolved())
{
	builder.Configuration.ResolveAllSettings(
		builder.Environment,
		Integration.SingleConfigurationSettingRedirectingToTheFullConfiguration.ConfigurationLocationMainIdentifier,
		Integration.SingleConfigurationSettingRedirectingToTheFullConfiguration.ConfigurationLocationFallbackIdentifier,
		ConfigurationKeyFilters.ExplicitPublicAndImplicitPrivate);
}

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
