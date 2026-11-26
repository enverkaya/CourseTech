using CourseTech.Data;
using CourseTech.Entities;
using CourseTech.Services;
using CourseTech.Services.Interfaces;
using CourseTech.Settings;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Infrastructure;
using System.Net;
using System.Security.Cryptography;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// MVC Controller ve View desteğini ekler. Güvenli olmayan HTTP metotlarında
// anti-forgery doğrulamasını varsayılan hale getirir.
builder.Services.AddControllersWithViews(options =>
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute()));

// Anti-forgery çerezinin yalnızca güvenli bağlantı ve aynı site üzerinden
// gönderilmesini sağlar.
builder.Services.AddAntiforgery(options =>
{
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
    options.Cookie.SameSite = SameSiteMode.Strict;
});

// Uygulama görselleri en fazla 5 MB kabul ettiği için istek gövdesini de
// erken aşamada makul bir üst sınırla kısıtlar.
builder.Services.Configure<FormOptions>(options =>
    options.MultipartBodyLengthLimit = 6 * 1024 * 1024);

// İletişim formu ve giriş işlemlerine IP bazlı istek sınırı uygular.
builder.Services.AddRateLimiter(options =>
{
    // İstek sınırı aşıldığında HTTP 429 durum kodu döndürülür.
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // İletişim formuna aynı IP adresinden dakikada en fazla 3 istek yapılabilir.
    options.AddPolicy("contact-form", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 3,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));

    // Giriş işlemlerine aynı IP adresinden dakikada en fazla 10 istek yapılabilir.
    // Farklı kullanıcı adlarıyla yapılan yoğun giriş denemelerini sınırlar.
    options.AddPolicy("login", httpContext =>
        RateLimitPartition.GetFixedWindowLimiter(
            partitionKey: httpContext.Connection.RemoteIpAddress?.ToString()
                ?? "unknown",
            factory: _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = 10,
                Window = TimeSpan.FromMinutes(1),
                QueueLimit = 0,
                AutoReplenishment = true
            }));
});

// Güvenli yapılandırma kaynaklarından SQL Server bağlantısını alır.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("DefaultConnection bağlantısı bulunamadı.");

// ApplicationDbContext sınıfını SQL Server ile kullanacak şekilde kaydeder.
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ASP.NET Core Identity kullanıcı ve rol yönetimini ekler.
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    // Şifre en az 8 karakter olmalıdır.
    options.Password.RequiredLength = 8;

    // Şifrede en az bir rakam bulunmalıdır.
    options.Password.RequireDigit = true;

    // Şifrede en az bir küçük harf bulunmalıdır.
    options.Password.RequireLowercase = true;

    // Şifrede en az bir büyük harf bulunmalıdır.
    options.Password.RequireUppercase = true;

    // Şifrede özel karakter bulunmalıdır.
    options.Password.RequireNonAlphanumeric = true;

    // E-posta adresinin benzersiz olması zorunlu değildir.
    options.User.RequireUniqueEmail = false;

    // Kullanıcı adında izin verilen karakterler.
    options.User.AllowedUserNameCharacters =
        "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+";

    // Hesap 5 başarısız girişten sonra kilitlenir.
    options.Lockout.MaxFailedAccessAttempts = 5;

    // Hesap kilidi 5 dakika sürer.
    options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);

    // Yeni oluşturulan kullanıcılar da kilitleme sistemine dahildir.
    options.Lockout.AllowedForNewUsers = true;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

// Kullanıcının güvenlik damgasını düzenli aralıklarla doğrular.
// Güvenlik damgası değiştirildiğinde eski oturumların geçersiz kılınmasını sağlar.
builder.Services.Configure<SecurityStampValidatorOptions>(options =>
{
    options.ValidationInterval = TimeSpan.FromMinutes(1);
});

// Identity giriş ve yetkisiz erişim yönlendirmelerini belirler.
builder.Services.ConfigureApplicationCookie(options =>
{
    // Giriş yapmamış kullanıcıların yönlendirileceği sayfa.
    options.LoginPath = "/Account/Login";

    // Yetkisi olmayan kullanıcıların yönlendirileceği sayfa.
    options.AccessDeniedPath = "/Account/AccessDenied";

    // Oturum çerezinin geçerlilik süresi.
    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);

    // Aktif kullanımda oturum süresinin yenilenmesini sağlar.
    options.SlidingExpiration = true;

    // Oturum çerezine yalnızca HTTPS üzerinden erişilmesini sağlar.
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;

    // JavaScript üzerinden oturum çerezine erişimi engeller.
    options.Cookie.HttpOnly = true;

    // Kimlik çerezinin siteler arası isteklerde gönderilmesini sınırlar.
    options.Cookie.SameSite = SameSiteMode.Lax;
    options.Cookie.IsEssential = true;
});

// Görsel işlemleri için ImageService kaydı.
builder.Services.AddScoped<IImageService, ImageService>();

// Yönetim ana sayfasındaki gerçek zamanlı özet verileri hazırlar.
builder.Services.AddScoped<IDashboardService, DashboardService>();

// Tahsilat makbuzları için PDF servisini kaydeder.
builder.Services.AddScoped<IPdfService, PdfService>();

// SMTP ayarlarını yapılandırma dosyalarından ve güvenli kaynaklardan okur.
builder.Services.AddOptions<SmtpSettings>()
    .Bind(builder.Configuration.GetSection(SmtpSettings.SectionName))
    .ValidateDataAnnotations()
    .Validate(
        settings => !string.IsNullOrWhiteSpace(settings.Host)
            && !string.IsNullOrWhiteSpace(settings.Username)
            && !string.IsNullOrWhiteSpace(settings.Password)
            && !string.IsNullOrWhiteSpace(settings.SenderName)
            && !string.IsNullOrWhiteSpace(settings.SenderEmail),
        "SMTP ayarları eksik veya geçersiz.")
    .ValidateOnStart();

// E-posta gönderme servisini Dependency Injection sistemine kaydeder.
builder.Services.AddScoped<IEmailService, EmailService>();

// QuestPDF Community lisansını ayarlar.
// Kullanımın Community lisans koşullarına uygun olması gerekir.
QuestPDF.Settings.License = LicenseType.Community;

var app = builder.Build();

// Proxy adresleri yalnızca dağıtım yapılandırmasında açıkça tanımlanır.
var trustedProxies = app.Configuration
    .GetSection("Security:TrustedProxies").Get<string[]>() ?? [];
if (trustedProxies.Length > 0)
{
    var forwardedHeaders = new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
        ForwardLimit = 1
    };
    forwardedHeaders.KnownIPNetworks.Clear();
    forwardedHeaders.KnownProxies.Clear();

    foreach (var configuredProxy in trustedProxies)
    {
        if (!IPAddress.TryParse(configuredProxy, out var address) ||
            IPAddress.Any.Equals(address) || IPAddress.IPv6Any.Equals(address))
        {
            throw new InvalidOperationException("Security:TrustedProxies geçerli proxy IP adresleri içermelidir.");
        }

        forwardedHeaders.KnownProxies.Add(address);
    }

    // HTTPS yönlendirmesi ve IP tabanlı istek sınırı doğru istemciyi görür.
    app.UseForwardedHeaders(forwardedHeaders);
}

// Geliştirme ortamı dışında hata yönetimini etkinleştirir.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    // Tarayıcıya HTTPS kullanımını zorunlu kılan HSTS başlığını ekler.
    app.UseHsts();
}

// HTTP isteklerini HTTPS adresine yönlendirir.
app.UseHttpsRedirection();

const string baseContentPolicy =
    "object-src 'none'; base-uri 'self'; frame-ancestors 'none'; form-action 'self'";
// Typed.js 3.0.0'ın eklediği imleç stilinin tam SHA-256 özeti.
const string typedCursorStyleHash = "'sha256-ESwzs/pwk6xVxIZH3YCxHKVRV9YGR02+QzCza+PCibs='";
var cspReportOnly = app.Configuration.GetValue<bool>("Security:CspReportOnly");

// Tarayıcı tarafında yaygın içerik yorumlama, çerçeveleme ve gereksiz cihaz
// yetkisi risklerine karşı güvenlik başlıklarını ekler.
app.Use(async (context, next) =>
{
    // Yalnızca görünümün ürettiği satır içi script ve stil bloklarına izin verir.
    var nonce = Convert.ToBase64String(RandomNumberGenerator.GetBytes(16));
    context.Items["CspNonce"] = nonce;
    var contentPolicy = baseContentPolicy +
        $"; default-src 'none'; script-src 'self' 'nonce-{nonce}'; script-src-attr 'none'" +
        $"; style-src 'self' 'nonce-{nonce}' {typedCursorStyleHash} https://rsms.me https://fonts.googleapis.com" +
        "; style-src-attr 'unsafe-inline'; font-src 'self' https://rsms.me https://fonts.gstatic.com" +
        "; img-src 'self' data: blob:; connect-src 'self'";

    context.Response.OnStarting(() =>
    {
        context.Response.Headers["X-Content-Type-Options"] = "nosniff";
        context.Response.Headers["X-Frame-Options"] = "DENY";
        context.Response.Headers["Referrer-Policy"] =
            "strict-origin-when-cross-origin";
        context.Response.Headers["Permissions-Policy"] =
            "camera=(), microphone=(), geolocation=()";
        context.Response.Headers["Content-Security-Policy"] =
            cspReportOnly ? baseContentPolicy : contentPolicy;

        // Uyumluluk kontrolü sırasında temel güvenlik direktifleri yürürlükte kalır.
        if (cspReportOnly)
            context.Response.Headers["Content-Security-Policy-Report-Only"] = contentPolicy;

        return Task.CompletedTask;
    });

    await next();
});

// Derlemeden sonra yüklenen görseller statik varlık manifestinde bulunmaz.
// Yalnızca görsel yükleme dizinini ve kabul edilen görsel türlerini diskten sunar.
var uploadContentTypes = new FileExtensionContentTypeProvider(
    new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
    {
        [".jpg"] = "image/jpeg",
        [".jpeg"] = "image/jpeg",
        [".png"] = "image/png",
        [".gif"] = "image/gif",
        [".webp"] = "image/webp"
    });

app.UseWhen(context => context.Request.Path.StartsWithSegments("/uploads"),
    uploads => uploads.UseStaticFiles(new StaticFileOptions
    {
        ContentTypeProvider = uploadContentTypes
    }));

// Gelen isteklerin hangi Controller'a gideceğini belirler.
app.UseRouting();

// Endpoint bazlı istek sınırlarını uygular.
app.UseRateLimiter();

// Kullanıcının kimliğini doğrular.
app.UseAuthentication();

// Kullanıcının erişim yetkilerini kontrol eder.
app.UseAuthorization();

// .NET 10 statik dosya desteğini etkinleştirir.
app.MapStaticAssets();

// Varsayılan olarak Login sayfasını açar.
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Account}/{action=Login}/{id?}")
    .WithStaticAssets();

// Uygulama başladığında Identity rollerini ve ilk Admin hesabını oluşturur.
using (var scope = app.Services.CreateScope())
{
    await IdentitySeeder.SeedAsync(
        scope.ServiceProvider,
        app.Configuration);
}

// Uygulamayı başlatır.
app.Run();
