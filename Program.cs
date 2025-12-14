using hits.blazor.datingapp.fabritsiusao;
using hits.blazor.datingapp.fabritsiusao.Services;
using hits.blazor.datingapp.fabritsiusao.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor();

// Add database context
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite("Data Source=datingapp.db"));

// Register services
builder.Services.AddScoped<DatabaseService>();
builder.Services.AddScoped<ProfileService>();
builder.Services.AddScoped<MessageService>();
builder.Services.AddSingleton<ImageService>();
builder.Services.AddSingleton<AuthService>();

// Add logging
builder.Services.AddLogging();

var app = builder.Build();

// Ensure database is created and migrated
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    dbContext.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub();
app.MapFallbackToPage("/_Host");

app.Run();