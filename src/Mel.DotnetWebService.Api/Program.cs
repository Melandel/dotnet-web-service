using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
	app.MapScalarApiReference(options =>
	{
		options
			.WithDefaultHttpClient(ScalarTarget.Shell, ScalarClient.Curl)
			.WithFeaturedClients(
				new(ScalarTarget.Shell, ScalarClient.Curl),
				new(ScalarTarget.JavaScript, ScalarClient.Fetch),
				new(ScalarTarget.CSharp, ScalarClient.HttpClient));
	});
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
