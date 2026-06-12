var builder = WebApplication.CreateBuilder(args);


// Add services to the container.

builder.Services.AddControllers();
builder.Services.AddScoped<
IEnrollmentService, EnrollmentService>();
builder.Services.AddAuthentication(options =>
{
    // Sets the default authentication scheme to JWT Bearer
    options.DefaultAuthenticateScheme = "Bearer";
    options.DefaultChallengeScheme = "Bearer";
})
.AddJwtBearer("Bearer", options =>
{
    // Configures the JWT Bearer authentication handler
    options.Authority = "https://localhost:5001"; // IdentityServer URL
    options.Audience = "tms_api"; // API resource name
    options.RequireHttpsMetadata = true; // Ensure HTTPS is used
});
builder.Services.AddAuthorization(options =>
{
    // Example: Create a strict policy requiring a specific user role
    options.AddPolicy("RequireAdminRole", policy => policy.RequireRole("Admin"));
});
builder.Host.UseDefaultServiceProvider(
o =>
{
o.ValidateScopes = true;
o.ValidateOnBuild = true;
});
var app = builder.Build();
app.UseMiddleware<RequestLoggingMiddleware>();
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
}

app.UseHttpsRedirection();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/api/assessments/results", () => Results.Ok(new
{
    courseCode = "CS-101", 
    studentId = "S-001",
    letterGrade = "A"
}))
.RequireAuthorization(); 
app.MapControllers();

app.Run();
