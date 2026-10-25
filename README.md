# Flight Reservation System

Bir havayolu şirketinin uçaklarını, havalimanlarını, uçuşlarını, yolcularını, rezervasyonlarını ve biletlerini yöneten **C# konsol uygulaması**. Proje N-Tier mimariyle, Entity Framework Core ve SQL Server üzerinde geliştirilmiştir.

## Kullanılan teknolojiler

- C# / .NET 10 Console Application
- Entity Framework Core 10 (ORM) + SQL Server
- EF Core Migrations
- Fluent API entity konfigürasyonları
- Generic Repository Pattern
- DTO'lar ve AutoMapper
- Dependency Injection (`Microsoft.Extensions.DependencyInjection`)
- async / await, LINQ
- Transaction (çok adımlı veritabanı işlemleri için)

## Mimari

| Katman | Proje | İçerik |
|---|---|---|
| Domain | `FlightReservationSystem.Entity` | Entity'ler (`Models`), enum'lar (`Enums`), ortak temel sınıflar (`Common`) |
| Persistence | `FlightReservationSystem.DataAccess` | `DbContext`, Fluent API konfigürasyonları, Generic Repository (arayüz + implementasyon), migration'lar |
| Application | `FlightReservationSystem.Business` | DTO'lar, servis arayüzleri ve implementasyonları, iş kuralları, AutoMapper profili |
| Presentation | `FlightReservationSystem.Presentation` | Konsol menüsü, kullanıcı girdisi, sonuçların gösterilmesi, DI kurulumu |

Konsol katmanı repository'leri doğrudan çağırmaz; tüm veritabanı işlemleri servis katmanı üzerinden yapılır. Servisler DI ile arayüzleri üzerinden (`IFlightService` vb.) kullanılır ve her menü işlemi için yeni bir DI scope'u (yeni `DbContext`) açılır.

## Entity'ler

`Aircraft`, `Airport`, `Flight`, `Passenger`, `Reservation`, `Ticket`, `FlightPriceRule`

Enum'lar: `AircraftStatus`, `FlightStatus`, `ReservationStatus`, `TicketStatus`, `ClassType`

Tüm entity'ler `CreatedDate` / `UpdatedDate` alanlarını içeren `AuditEntity` sınıfından türer.

## İş kuralları

- Uçuşun varış zamanı kalkış zamanından sonra olmalıdır.
- Aynı uçağa zamanı çakışan uçuşlar atanamaz.
- Bakımda (`Maintenance`) olan uçağa yeni uçuş atanamaz.
- Rezervasyon için yolcu ve uçuş mevcut olmalı; sadece `Scheduled` durumundaki ve henüz kalkmamış uçuşlara rezervasyon yapılabilir (iptal edilmiş uçuşa rezervasyon yapılamaz).
- Koltuk seçilen bilet sınıfına uygun olmalıdır (aşağıdaki koltuk düzenine bakın).
- Aynı uçuşta aynı koltuk iki aktif bilete verilemez. Bu kural hem serviste hem de **veritabanında** (`Tickets` tablosunda `FlightId + SeatNumber` üzerinde, iptal edilmemiş biletler için filtreli unique index) uygulanır.
- İptal edilen biletin koltuğu yeniden satışa açılır.
- Bilet fiyatı kullanıcıdan alınmaz; uçuşun fiyat kuralından (`BasePrice`, `DiscountPercentage`) sistem tarafından hesaplanır.
- Bir sınıfta satılabilecek koltuk sayısı, uçağın o sınıftaki koltuk sayısı ile fiyat kuralındaki `AvailableSeatLimit` değerinden küçük olanıdır.
- 24 saat içinde onaylanmayan veya uçuşu kalkmış `Pending` rezervasyonlar otomatik olarak `Expired` olur (ana menü her açıldığında kontrol edilir) ve biletleri iptal edilir.
- Uçuş iptal edildiğinde bekleyen/onaylı rezervasyonları ve biletleri de iptal edilir.
- Rezervasyon iptal edildiğinde biletleri de iptal edilir.
- Bilet eklendiğinde/iptal edildiğinde rezervasyonun toplam fiyatı güncellenir.
- Gelir ve satılan bilet raporları sadece onaylanmış (`Confirmed`) rezervasyonların iptal edilmemiş biletlerini sayar.

### Koltuk düzeni

Her sırada 3 koltuk vardır: `A`, `B`, `C`. Önce business sıraları, ardından economy sıraları gelir.

Örnek: 6 business + 30 economy koltuklu bir uçakta `1A`–`2C` business, `3A`–`12C` economy koltuklardır.

## Kurulum

### Gereksinimler

- .NET 10 SDK
- SQL Server (LocalDB veya tam sürüm)
- Visual Studio 2026 (veya `dotnet` CLI)

### Bağlantı cümlesi

Bağlantı cümlesi `FlightReservationSystem.DataAccess/Contexts/FlightReservationSystemDbContext.cs` içindeki `OnConfiguring` metodundadır:

```
Server=localhost;Database=FlightReservationSystemDb;Trusted_Connection=True;TrustServerCertificate=true;
```

Kendi SQL Server'ınıza göre `Server` değerini değiştirin.

### Veritabanını oluşturma

Visual Studio → **Package Manager Console** (Default project: `FlightReservationSystem.DataAccess`, Startup project: `FlightReservationSystem.Presentation`):

```
Update-Database
```

veya CLI ile:

```
dotnet ef database update --project FlightReservationSystem.DataAccess --startup-project FlightReservationSystem.Presentation
```

### Çalıştırma

Startup project olarak `FlightReservationSystem.Presentation` seçin ve çalıştırın (F5), ya da:

```
dotnet run --project FlightReservationSystem.Presentation
```

## Konsol menüsü

```
1. Aircraft Management
2. Airport Management
3. Flight Management
4. Passenger Management
5. Reservation Management
6. Ticket Management
7. Flight Price Rule Management
8. Reports
0. Exit
```

Her bölümde ekleme, güncelleme, silme/iptal, listeleme ve ID'ye göre arama işlemleri bulunur. Ek olarak uçuş arama (rota, tarih, sınıf ve fiyat aralığı), boş koltuk kontrolü, sayfalı uçuş listesi, yolcunun rezervasyon/biletleri ve gelir raporları gibi işlemler vardır.

### Örnek akış

1. Havalimanı ve uçak ekleyin.
2. Uçuş oluşturun.
3. Uçuş için Economy ve Business fiyat kuralı ekleyin.
4. Yolcu ekleyin.
5. Rezervasyon oluşturun (koltuk + sınıf seçerek). Rezervasyon `Pending` durumunda başlar.
6. Rezervasyonu onaylayın (`Confirm`). Onaylı rezervasyona sonradan bilet eklenebilir.
7. Raporlar menüsünden geliri ve boş koltukları görüntüleyin.
