using Microsoft.EntityFrameworkCore;
using TaskTrackerApi.Data; // আপনার Data ফোল্ডারের নেমস্পেস

var builder = WebApplication.CreateBuilder(args);

// ১. কন্ট্রোলার সাপোর্ট যোগ করা (এটি বাদ পড়েছিল হয়তো)
builder.Services.AddControllers();

// ২. সোয়াগার (Swagger) যোগ করা যাতে আমরা API টেস্ট করতে পারি
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ৩. PostgreSQL কানেকশন কনফিগার করা
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

// ৪. ডেভেলপমেন্ট মোডে সোয়াগার চালু করা
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

// ৫. কন্ট্রোলারগুলো ম্যাপ করা (এটি ছাড়া API কাজ করবে না)
app.MapControllers();

app.Run();