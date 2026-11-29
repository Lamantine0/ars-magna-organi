using ArsMagnaOrgani.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddRazorPages();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton(FestivalData.Load(
    Path.Combine(AppContext.BaseDirectory, "Data", "festival.json")));

var app = builder.Build();

app.UseStaticFiles();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();
app.MapRazorPages();
app.Run();
