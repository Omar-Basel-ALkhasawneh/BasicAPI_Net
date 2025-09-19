using ContactsApi.Data;
using ContactsApi.Models;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
//var cs = builder.Configuration.GetConnectionString("DefaultConnection"); // read about it later
//builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(cs));

// Add services to the container.

//builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer(); // generat API 
builder.Services.AddSwaggerGen(); // Swagger 
var cs = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(opt => opt.UseSqlServer(cs)); // it must before builder
var app = builder.Build();

// Apply migrations on startup (dev-friendly)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Serve wwwroot/index.html
app.UseDefaultFiles();   // looks for index.html
app.UseStaticFiles(); // read about it 

// ---- Minimal API endpoints ----
app.MapGet("/api/contacts", async (AppDbContext db) =>
    await db.contacts.AsNoTracking().OrderBy(c => c.id).ToListAsync());

app.MapGet("/api/contacts/{id:int}", async (int id, AppDbContext db) =>
    await db.contacts.FindAsync(id) is Contacts c ? Results.Ok(c) : Results.NotFound());

app.MapPost("/api/contacts", async (Contacts input, AppDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(input.name) || string.IsNullOrWhiteSpace(input.email))
        return Results.BadRequest("name and email are required.");
    db.contacts.Add(input);
    await db.SaveChangesAsync();
    return Results.Created($"/api/contacts/{input.id}", input);
});

app.MapPut("/api/contacts/{id:int}", async (int id, Contacts updated, AppDbContext db) =>
{
    var contact = await db.contacts.FindAsync(id);
    if (contact is null) return Results.NotFound();
    contact.name = updated.name;
    contact.email = updated.email;
    contact.phone = updated.phone;
    contact.age = updated.age;
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.MapDelete("/api/contacts/{id:int}", async (int id, AppDbContext db) =>
{
    var contact = await db.contacts.FindAsync(id);
    if (contact is null) return Results.NotFound();
    db.contacts.Remove(contact);
    await db.SaveChangesAsync();
    return Results.NoContent();
});

app.Run();