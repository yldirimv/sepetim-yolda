# Sepetim Yolda

ASP.NET Core ile geliştirilmiş, API ve MVC mimarisini birlikte kullanan bir market yönetim ve sipariş sistemi.

## Proje Yapısı

Proje iki ayrı katmandan oluşmaktadır.

**MarketAPI** — Bağımsız CRUD işlemleri (Dapper) için RESTful API katmanı. Çalışan, market ve duyuru yönetimini karşılar.

**MarketMVC** — Kullanıcı arayüzü katmanı. Hem API'ye istek atarak veri çeker hem de kendi veritabanındaki müşteri, ürün, sipariş ve sipariş kalemlerini yönetir. (EntityFramework)

## Veritabanları

**marketapidb**
- Employees
- Markets
- Announcements

**marketmvcdb**
- Customers
- Products
- Orders
- OrderItems

## Kullanıcı Rolleri

**Admin** — EmployeeRole alanı Admin olan çalışanlar giriş yapabilir. Ürün ekleme, silme ve güncelleme yetkisine sahiptir. Çalışanlar, marketler ve duyurular için listeleme yapabilir.

**Müşteri** — Kayıt olup giriş yapabilir. Ürünleri listeleyip sepete ekleyebilir, sepet üzerinden sipariş tamamlayabilir. Duyuruları ve market şubelerini görüntüleyebilir.

## Özellikler

- Admin ve müşteri için ayrı giriş paneli
- Session tabanlı kimlik doğrulama
- HttpClient ile MVC'den API'ye veri çekme
- Sepet yönetimi (ürün ekle, adet artır/azalt, ürün çıkar)
- Sipariş tamamlama ve popup onay ekranı
- Teslimat adresi seçimi (kayıtlı adres veya farklı adres)
- Entity Framework Core ile Code First yaklaşımı

## Kullanılan Teknolojiler

- ASP.NET Core MVC
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Newtonsoft.Json
- Tabler Icons
## Ekran Görüntüleri

![Admin Giriş](marketmvc/screenshots/admin-login-page.png)
![Admin Dashboard](marketmvc/screenshots/admin-dashboard.png)
![Müşteri Sipariş](marketmvc/screenshots/customer-cart-order.png)

## Kurulum

1. Repoyu klonlayın.
2. Her iki projedeki `appsettings.json` dosyasına kendi SQL Server bağlantı dizginizi yazın.
3. MarketAPI projesinde Package Manager Console üzerinden `Update-Database` komutunu çalıştırın.
4. MarketMVC projesinde aynı komutu tekrar çalıştırın.
5. Visual Studio'da her iki projeyi birden başlatmak için çoklu başlangıç projesi ayarını yapın.
6. Projeyi çalıştırın.

## Varsayılan Giriş Bilgileri

**Admin**
- E-posta: ahmet@sepetimyolda.com
- Şifre: 123456

**Müşteri**
- E-posta: ali@mail.com
- Şifre: 123456

> Not: Bu proje eğitim amaçlıdır. Şifreler hashlenmeden saklanmaktadır.