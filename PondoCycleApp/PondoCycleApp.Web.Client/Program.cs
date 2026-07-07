using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using PondoCycleApp.Shared.Services;
using PondoCycleApp.Web.Client.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Add device-specific services used by the PondoCycleApp.Shared project
builder.Services.AddSingleton<IFormFactor, FormFactor>();

await builder.Build().RunAsync();
