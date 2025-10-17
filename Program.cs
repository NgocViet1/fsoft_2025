using Microsoft.EntityFrameworkCore;
using MyApp.Models;
 
var builder = WebApplication.CreateBuilder(args);
 
 
builder.Services.AddDbContext<Books2Context>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("PostgresConnection")));
 
builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<IBookService, BookService>();
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();
builder.Services.AddScoped<IAuthorService, AuthorService>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
   builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IUseraccountRepository, UseraccountRepository>();
builder.Services.AddScoped<IUseraccountService, UseraccountService>();
 
builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();
  builder.Services.AddScoped<IPublisherService, PublisherService>();
 
  builder.Services.AddScoped<IBookFeedbackRepository, BookFeedbackRepository>();
  builder.Services.AddScoped<IBookFeedbackService, BookFeedbackService>();
  builder.Services.AddScoped<IFavoriteService, FavoriteService>();
builder.Services.AddScoped<IFavoriteRepository, FavoriteRepository>();
builder.Services.AddScoped<OnlineUserTracker>();
 
 
// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
 
 
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(10);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
 
var app = builder.Build();
 
// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
 
app.UseHttpsRedirection();
app.UseStaticFiles();
 
app.UseRouting();
app.UseSession();
app.UseMiddleware<AdminOnlyMiddleware>();
app.UseAuthorization();
 
app.MapRazorPages();
app.MapFallbackToPage("/Account/Login");
 
app.Run();
 