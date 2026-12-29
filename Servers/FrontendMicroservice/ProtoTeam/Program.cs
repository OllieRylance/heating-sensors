using ProtoTeam.Components;
using ProtoTeam.Core;
using ProtoTeam.Services;

var builder = WebApplication.CreateBuilder(args);

// Add bootstrap addons
builder.Services.AddBlazorBootstrap();

// Add API services
builder.Services.AddHttpClient();

builder.Services.AddHttpClient<IRoomService, RoomService>(client =>
{
    client.BaseAddress = new Uri("http://127.0.0.1:5671/");
});

builder.Services.AddSingleton<RoomStateService>();
builder.Services.AddHostedService<PollingService>();


// Add services to the container.
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
