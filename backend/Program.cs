using Antrakt.Services;
using Antrakt.Data;
using Antrakt.Auth;
using Antrakt.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;

var builder=WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddSingleton<IAppInfoService,AppInfoService>();
var connection=builder.Configuration.GetConnectionString("Default")
    ?? throw new InvalidOperationException("Set ConnectionStrings:Default using user-secrets.");
builder.Services.AddDbContext<AppDbContext>(options=>options.UseNpgsql(connection));
builder.Services.AddScoped<IBookingService,BookingService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<IActor,HttpActor>();
builder.Services.AddScoped<IPasswordHasher<User>,PasswordHasher<User>>();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(options=>{
    options.Cookie.Name="Antrakt.Session";
    options.Cookie.HttpOnly=true;
    options.Cookie.SameSite=SameSiteMode.Strict;
    options.Cookie.SecurePolicy=CookieSecurePolicy.SameAsRequest;
    options.ExpireTimeSpan=TimeSpan.FromHours(2);
    options.SlidingExpiration=false;
    options.Events.OnRedirectToLogin=context=>{context.Response.StatusCode=401;return Task.CompletedTask;};
    options.Events.OnRedirectToAccessDenied=context=>{context.Response.StatusCode=403;return Task.CompletedTask;};
});
builder.Services.AddAuthorization();
builder.Services.AddCors(options=>options.AddPolicy("VueLocal",policy=>policy.WithOrigins("http://localhost:5173").AllowAnyHeader().AllowAnyMethod().AllowCredentials()));
var app=builder.Build();

app.UseCors("VueLocal");
app.UseMiddleware<ApiErrorMiddleware>();
// Защита cookie API от браузерного CSRF: запросы с чужим Origin запрещены.
app.Use(async (context,next)=>{
    if(!HttpMethods.IsGet(context.Request.Method)&&!HttpMethods.IsHead(context.Request.Method)&&!HttpMethods.IsOptions(context.Request.Method))
    {
        var origin=context.Request.Headers.Origin.ToString();
        if(origin!="" && origin!="http://localhost:5173" && origin!="http://localhost:5000")
        {context.Response.StatusCode=403;return;}
    }
    await next();
});
if(app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    await DemoAccountInitializer.Initialize(app.Services,app.Configuration);
}
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/health",()=>Results.Ok(new{status="ok"})).WithName("Health").WithTags("Service");
app.MapControllers();
app.Run();
