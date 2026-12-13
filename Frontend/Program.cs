using DataAccess.Context;
using DataAccess.Repositories;
using Frontend.Services.DocumentGeneration;
using Frontend.Services.DocumentStorage;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Drawing;

// link the fonts used for QuestPDF bs
FontManager.RegisterFontsFromDirectory("wwwroot/fonts");

var builder = WebApplication.CreateBuilder(args);

// Link database to application
var connectionString = builder.Configuration.GetConnectionString("ConReference")
    ?? throw new InvalidOperationException("Connection string 'ConReference' not found.");
builder.Services.AddDbContext<EventDbContext>(options =>
    options.UseNpgsql(connectionString));
//builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// add repositories / database representations
builder.Services.AddScoped<IEventRepository, EventRepository>();

// Add services to the container.
string storageStrat = builder.Configuration.GetRequiredSection("DocumentStorage").GetValue<string>("Strategy")
    ?? throw new InvalidOperationException("DocumentStorage.Strategy is not provided.");
if (storageStrat.Equals("host", StringComparison.CurrentCultureIgnoreCase))
{
    string storagePath = builder.Configuration.GetRequiredSection("DocumentStorage").GetValue<string>("Path")
        ?? throw new InvalidOperationException("DocumentStorage.Path is not provided.");
    builder.Services.AddScoped<IDocumentStorage>(
        _ => new HostedDocumentStorage(storagePath));
}
else{
    builder.Services.AddScoped<IDocumentStorage, NoSaveDocumentStorage>();
}
builder.Services.AddSingleton<EventDocumentFactory>();
builder.Services.AddScoped<DocumentGenerationService>();

// Add MVC setup for pages and views
builder.Services
    .AddControllersWithViews(options =>
    {
        var messages = options.ModelBindingMessageProvider;

        // better formatting for error messages
        messages.SetAttemptedValueIsInvalidAccessor(
            (value, fieldName) => $"'{value}' is not a valid value for {fieldName}.");

        messages.SetUnknownValueIsInvalidAccessor(
            fieldName => $"The value for {fieldName} is invalid.");

        messages.SetNonPropertyAttemptedValueIsInvalidAccessor(
            value => $"'{value}' is not a valid value.");

        messages.SetValueMustNotBeNullAccessor(
            fieldName => $"{fieldName} cannot be left empty.");
    });

var app = builder.Build();

// run missing migrations before doing anything else
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<EventDbContext>();

    if ((await db.Database.GetPendingMigrationsAsync()).Any())
        await db.Database.MigrateAsync();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/Error", "?statusCode={0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

// to allow PUT and DELETE http signals
app.UseHttpMethodOverride(new HttpMethodOverrideOptions{
    FormFieldName = "_method"
});
app.UseRouting();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
