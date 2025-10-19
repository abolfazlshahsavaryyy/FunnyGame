using SenSen.Hubs;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddSignalR();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", p =>
        p.AllowAnyHeader()
         .AllowAnyMethod()
         .AllowAnyOrigin());
});

var app = builder.Build();
app.UseCors("AllowAll");
app.UseStaticFiles();  // <-- add this line

app.MapHub<GameHub>("/gamehub");
app.Run();
