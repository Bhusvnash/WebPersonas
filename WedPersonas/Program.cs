using WedPersonas.Models;

LoadDotEnv();

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
		?? builder.Configuration["DB_CONNECTION_STRING"]
		?? throw new InvalidOperationException("No se encontro la cadena de conexion. Configura DB_CONNECTION_STRING o ConnectionStrings:DefaultConnection.");

PersonaModel.Configure(connectionString);

// Add services to the container.
builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
		app.UseExceptionHandler("/Home/Error");
		// The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
		app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
		name: "default",
		pattern: "{controller=Home}/{action=Index}/{id?}")
		.WithStaticAssets();
app.Run();

static void LoadDotEnv()
{
		var candidates = new[]
		{
				Path.Combine(Directory.GetCurrentDirectory(), ".env"),
				Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), "..", ".env")),
		};

		var envPath = candidates.FirstOrDefault(File.Exists);
		if (envPath is null)
				return;

		foreach (var rawLine in File.ReadAllLines(envPath))
		{
				var line = rawLine.Trim();
				if (string.IsNullOrEmpty(line) || line.StartsWith('#'))
						continue;

				if (line.StartsWith("export ", StringComparison.Ordinal))
						line = line["export ".Length..].TrimStart();

				var separatorIndex = line.IndexOf('=');
				if (separatorIndex <= 0)
						continue;

				var key = line[..separatorIndex].Trim();
				var value = line[(separatorIndex + 1)..].Trim();

				if (value.Length >= 2 &&
						((value.StartsWith('"') && value.EndsWith('"')) || (value.StartsWith('\'') && value.EndsWith('\''))))
				{
						value = value[1..^1];
				}

				if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
						Environment.SetEnvironmentVariable(key, value);
		}
}
