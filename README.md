# 🛒 UniBazaarLite: Event & Item Management

![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC%20%26%20Razor%20Pages-512BD4?style=for-the-badge&logo=dotnet)
![License](https://img.shields.io/badge/License-Educational-green?style=for-the-badge)

**UniBazaarLite**, ASP.NET Core 9.0 kullanılarak inşa edilmiş, üniversite toplulukları veya küçük gruplar için tasarlanmış web tabanlı bir etkinlik ve ürün yönetim platformudur. Hem **MVC** hem de **Razor Pages** yaklaşımlarını bir arada sunan hibrit bir mimariye sahiptir.

---

## 🏗️ Mimari Yapı

Proje, veriyi soyutlamak için **Repository Pattern** ve istek yönetimi için **Custom Middleware/Filters** kullanır.



### 🎯 Temel Fonksiyonlar
* 🔐 **Kimlik Doğrulama:** `FakeAuthMiddleware` ile basitleştirilmiş, cookie tabanlı güvenli geçiş sistemi.
* 📅 **Etkinlik Yönetimi:** Razor Pages mimarisi ile etkinlik oluşturma, listeleme ve kayıt işlemleri.
* 🛍️ **Ürün Yönetimi:** MVC Controller yapısı ile ürün CRUD işlemleri ve detay görüntüleme.
* 📸 **Medya Desteği:** Ürünler için dinamik dosya yükleme ve `/wwwroot/uploads/` yönetimi.
* 📊 **Aktivite Takibi:** `LogActivityFilter` ile tüm kullanıcı hareketlerinin izlenmesi.

### Teknoloji Stack
- **Framework**: ASP.NET Core 9.0
- **Mimari**: MVC + Razor Pages
- **Veri Depolama**: In-Memory Repositories (veritabanı olmadan)
- **Filtreleme**: Custom action filters (ValidateItemExistsFilter, LogActivityFilter)
- **Middleware**: FakeAuthMiddleware ile request intercepting
- **Validasyon**: Data Annotations ile model validation

## 📁 Proje Yapısı

```
UniBazaarLite/
├── Controllers/              # MVC Controller'ları
│   └── ItemsController.cs   # Ürün yönetimi endpoint'leri
├── Pages/                    # Razor Pages
│   ├── Auth/                # Kimlik doğrulama sayfaları
│   │   ├── SignIn.cshtml
│   │   ├── SignUp.cshtml
│   │   └── SignOut.cshtml
│   ├── Events/              # Etkinlik yönetimi sayfaları
│   │   ├── Index.cshtml
│   │   ├── Create.cshtml
│   │   └── Register.cshtml
│   └── Shared/              # Ortak layout ve bileşenler
├── Models/                   # Veri modelleri
│   ├── Item.cs              # Ürün modeli
│   ├── Event.cs             # Etkinlik modeli
│   ├── AppUser.cs           # Kullanıcı modeli
│   └── BindingModels/       # Form binding modelleri
├── Services/                 # Repository'ler
│   ├── IEventRepository.cs  # Abstract interface
│   ├── IItemRepository.cs   # Abstract interface
│   ├── InMemoryEventRepository.cs
│   ├── InMemoryItemRepository.cs
│   └── FakeUserStore.cs     # Sahte kullanıcı veritabanı
├── Filters/                  # Custom Action Filters
│   ├── LogActivityFilter.cs  # HTTP request'leri logla
│   ├── ValidateItemExistsFilter.cs
│   └── ValidateEntityExistsFilter.cs
├── Middleware/               # Custom Middleware
│   └── FakeAuthMiddleware.cs # Basitleştirilmiş authentication
├── wwwroot/                  # Statik dosyalar
│   ├── css/
│   ├── js/
│   ├── img/
│   ├── uploads/             # Yüklenen ürün resimleri
│   └── lib/                 # Bootstrap, jQuery vb.
└── Views/                    # Görünüm şablonları (Views)

```

## 🚀 Başlarken

### Ön Gereksinimler
- **.NET SDK 9.0** veya üzeri
- **Visual Studio Code** veya **Visual Studio**

### Kurulum ve Çalıştırma

1. **Projeyi klonlayın ve dizine girin**:
   ```bash
   cd Final
   ```

2. **Bağımlılıkları yükleyin**:
   ```bash
   dotnet restore
   ```

3. **Uygulamayı çalıştırın**:
   ```bash
   dotnet run
   ```

4. **Tarayıcıda açın**:
   ```
   https://localhost:7000
   (Port numarası launchSettings.json dosyasında belirtilmiştir)
   ```

## 📝 Ana Modeller

### Item (Ürün)
```csharp
public class Item
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public string Seller { get; set; }
    public DateTime PostedAt { get; set; }
    public string? PhotoPath { get; set; }
}
```

### Event (Etkinlik)
```csharp
public class Event
{
    public int Id { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public string? Location { get; set; }
    public int Capacity { get; set; }
}
```

## 🔌 API Endpoint'leri

### Ürün Yönetimi
- `GET /items` - Tüm ürünleri listele
- `GET /items/details/{id}` - Ürün detayını görüntüle
- `GET /items/create` - Ürün oluşturma formunu aç
- `POST /items/create` - Yeni ürün ekle
- `POST /items/remove/{id}` - Ürünü sil

### Etkinlik Yönetimi (Razor Pages)
- `GET /Events` - Tüm etkinlikleri listele
- `GET /Events/Create` - Etkinlik oluşturma formunu aç
- `POST /Events/Create` - Yeni etkinlik ekle
- `GET /Events/Register` - Evintiğe katılma sayfası

### Kimlik Doğrulama (Razor Pages)
- `GET /Auth/SignUp` - Kayıt sayfası
- `POST /Auth/SignUp` - Yeni kullanıcı kaydı
- `GET /Auth/SignIn` - Giriş sayfası
- `POST /Auth/SignIn` - Kullanıcı girişi
- `GET /Auth/SignOut` - Çıkış

## 🔐 Kimlik Doğrulama Sistemi

**FakeAuthMiddleware** kullanılarak basitleştirilmiş bir authentication sistemi uygulanmıştır:
- Cookie tabanlı authentication
- Sahte kullanıcı veritabanı (FakeUserStore)
- SignIn/SignUp/SignOut sayfaları

> ⚠️ **Not**: Bu sistem démonstrasyon amaçlıdır. Prodüksyon ortamında güvenli bir kimlik doğrulama sistemi (Identity, OAuth vb.) kullanın.

## 🔍 Özel Filtreler

### LogActivityFilter
Tüm HTTP isteklerini loglar (hangi sayfalar ziyaret edildi, hangi işlemler yapıldı vb.)

### ValidateItemExistsFilter
İstenen ürün mevcut değilse 404 hatası döndürür

### ValidateEntityExistsFilter
Genel entity validasyon için (generik filtre)

## 📸 Fotoğraf Yükleme

Yeni ürün eklerken resim dosyası yükleyebilirsiniz:
- Yüklenen dosyalar `/wwwroot/uploads/` klasörüne kaydedilir
- Desteklenen formatlar: JPG, PNG, GIF vb.

## 🛠️ Konfigürasyon

### appsettings.json
Uygulamayı yapılandırmak için `appsettings.json` dosyasını düzenleyin:
```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information"
    }
  },
  "AllowedHosts": "*"
}
```

### launchSettings.json
Debug ve Release mod ayarları için `Properties/launchSettings.json` dosyasını kontrol edin.

## 📦 Bağımlılıklar

Proje aşağıdaki NuGet paketlerine bağlıdır:
- ASP.NET Core Framework (dahili)
- Bootstrap (Frontend styling)
- jQuery (Frontend interactivity)
- jQuery Validation (Client-side validation)

## 🧪 Geliştirme Notları

- **In-Memory Storage**: Veriler RAM'de saklanır ve uygulama yeniden başlatılınca silinir
- **Repository Pattern**: Veri işlemleri için abstraction katmanı kullanılmıştır
- **Dependency Injection**: Tüm servisler Program.cs'te kaydedilmiştir

## 📚 Öğrenme Kaynakları

- [ASP.NET Core Dokumentasyon](https://docs.microsoft.com/aspnet/core/)
- [Razor Pages Rehberi](https://docs.microsoft.com/aspnet/core/razor-pages/)
- [MVC Mimarisi](https://docs.microsoft.com/aspnet/mvc/overview/older-versions-1/overview/asp-net-mvc-overview)

## 📄 Lisans

Bu proje eğitim amaçlı kullanılmak üzere oluşturulmuştur.

## 👨‍💻 Geliştirici Notları

- Tüm sayfa ve controller'lara başarılı gelmesi için kimlik doğrulama yapmanız gerekmektedir
- Yeni özellikler eklerken Dependency Injection kullanmayı unutmayın
- Yeni filtreler eklemek için Program.cs'te kaydedilmeleri gerekir

---

**Proje Durumu**: Geliştirme aşamasında ✅

Son güncelleme: Şubat 2026
