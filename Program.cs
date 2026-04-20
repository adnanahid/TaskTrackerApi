using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TaskTrackerApi.Data;
using TaskTrackerApi.Models;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// ১. CORS সার্ভিস যোগ করুন
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyMethod()
                  .AllowAnyHeader();
        });
});

// ১. কন্ট্রোলার সাপোর্ট
builder.Services.AddControllers();

// ২. সোয়াগার সাপোর্ট
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ৩. PostgreSQL কানেকশন
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

// ৪. Identity সেটিংস
builder.Services.AddIdentity<ApplicationUser, IdentityRole>()
    .AddEntityFrameworkStores<AppDbContext>()
    .AddDefaultTokenProviders();

// ৫. JWT কনফিগারেশন (এটি অবশ্যই builder.Build() এর আগে থাকতে হবে)
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrEmpty(jwtKey)) throw new Exception("JWT Key is missing in appsettings.json");

var key = Encoding.ASCII.GetBytes(jwtKey);

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(key),
        ValidateIssuer = true,
        ValidateAudience = true,
        ValidIssuer = builder.Configuration["Jwt:Issuer"],
        ValidAudience = builder.Configuration["Jwt:Audience"]
    };
});

// এখান থেকে অ্যাপ বিল্ড হওয়া শুরু
var app = builder.Build();

// ৬. ডেভেলপমেন্ট মোডে সোয়াগার
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowAll");

app.UseHttpsRedirection();

// ৭. মিডলওয়্যার অর্ডার (অর্ডার খুব গুরুত্বপূর্ণ)
app.UseAuthentication(); // কে ইউজার সেটা চেক করে
app.UseAuthorization();  // ইউজারের পারমিশন আছে কি না চেক করে

// ৮. কন্ট্রোলার ম্যাপ করা
app.MapControllers();

app.Run();