using NetReach.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register custom services
builder.Services.AddHttpClient<CryptomusService>();
builder.Services.AddSingleton<ProductService>();
builder.Services.AddSingleton<EmailService>();

// تعديل الـ CORS ليكون أكثر مرونة ويقبل الطلبات من أي مكان أثناء هذه المرحلة
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy =>
        {
            policy.AllowAnyOrigin()
                  .AllowAnyHeader()
                  .AllowAnyMethod();
        });
});

var app = builder.Build();

// تفعيل الـ Swagger دائماً لكي نتمكن من اختبار الـ API بسهولة بعد الرفع
app.UseSwagger();
app.UseSwaggerUI();

// تعطيل تحويل HTTPS التلقائي مؤقتاً لأن Render تتعامل مع هذا داخلياً
// app.UseHttpsRedirection(); 

app.UseCors("AllowAll");

app.UseAuthorization();

app.MapControllers();

// إعداد المنفذ (Port) ليتوافق مع Render
var port = Environment.GetEnvironmentVariable("PORT") ?? "8080";
app.Run($"http://0.0.0.0:{port}");