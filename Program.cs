var builder = WebApplication.CreateBuilder(args);

// Build
builder.Services.AddRazorPages(); //DI rezor web service
builder.Services.AddServerSideBlazor(); //DI blazor server service

var app = builder.Build();

//Use
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.MapBlazorHub(); // blazor middleware to make first page run
app.MapFallbackToPage("/_Host"); // chose first page to load

app.Run();
