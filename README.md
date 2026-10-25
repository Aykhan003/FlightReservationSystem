# Flight Reservation System

Aviaşirkətin təyyarələrini, hava limanlarını, uçuşlarını, sərnişinlərini, rezervasiyalarını və biletlərini idarə edən **C# konsol tətbiqi**. Layihə N-Tier arxitekturası ilə, Entity Framework Core və SQL Server üzərində hazırlanıb.

## İstifadə olunan texnologiyalar

- C# / .NET 10 Console Application
- Entity Framework Core 10 (ORM) + SQL Server
- EF Core Migrations
- Fluent API entity konfiqurasiyaları
- Generic Repository Pattern
- DTO-lar və AutoMapper
- Dependency Injection (`Microsoft.Extensions.DependencyInjection`)
- async / await, LINQ
- Transaction (çoxaddımlı verilənlər bazası əməliyyatları üçün)

## Arxitektura

| Qat | Layihə | Məzmun |
|---|---|---|
| Domain | `FlightReservationSystem.Entity` | Entity-lər (`Models`), enum-lar (`Enums`), ortaq baza sinifləri (`Common`) |
| Persistence | `FlightReservationSystem.DataAccess` | `DbContext`, Fluent API konfiqurasiyaları, Generic Repository (interfeys + implementasiya), migration-lar |
| Application | `FlightReservationSystem.Business` | DTO-lar, servis interfeysləri və implementasiyaları, biznes qaydaları, AutoMapper profili |
| Presentation | `FlightReservationSystem.Presentation` | Konsol menyusu, istifadəçidən məlumatın alınması, nəticələrin göstərilməsi, DI qurulması |

Konsol qatı repository-ləri birbaşa çağırmır; bütün verilənlər bazası əməliyyatları servis qatı vasitəsilə aparılır. Servislər DI ilə interfeysləri üzərindən (`IFlightService` və s.) istifadə olunur və hər menyu əməliyyatı üçün yeni DI scope (yeni `DbContext`) açılır.

## Entity-lər

`Aircraft`, `Airport`, `Flight`, `Passenger`, `Reservation`, `Ticket`, `FlightPriceRule`

Enum-lar: `AircraftStatus`, `FlightStatus`, `ReservationStatus`, `TicketStatus`, `ClassType`

Bütün entity-lər `CreatedDate` / `UpdatedDate` sahələrini saxlayan `AuditEntity` sinfindən törəyir.

## Biznes qaydaları

- Uçuşun çatma vaxtı yola düşmə vaxtından sonra olmalıdır.
- Eyni təyyarəyə vaxtları üst-üstə düşən uçuşlar təyin edilə bilməz.
- Texniki baxışda (`Maintenance`) olan təyyarəyə yeni uçuş təyin edilə bilməz.
- Rezervasiya üçün sərnişin və uçuş mövcud olmalıdır; yalnız `Scheduled` statusunda olan və hələ yola düşməmiş uçuşlara rezervasiya etmək olar (ləğv edilmiş uçuşa rezervasiya yaradılmır).
- Oturacaq seçilən bilet sinfinə uyğun olmalıdır (aşağıdakı oturacaq düzümünə baxın).
- Eyni uçuşda eyni oturacaq iki aktiv biletə verilə bilməz. Bu qayda həm servisdə, həm də **verilənlər bazasında** (`Tickets` cədvəlində `FlightId + SeatNumber` üzərində, ləğv edilməmiş biletlər üçün filtrli unique index) tətbiq olunur.
- Ləğv edilən biletin oturacağı yenidən satışa açılır.
- Bilet qiyməti istifadəçidən alınmır; uçuşun qiymət qaydasından (`BasePrice`, `DiscountPercentage`) sistem tərəfindən hesablanır.
- Bir sinifdə satıla biləcək oturacaq sayı təyyarənin həmin sinifdəki oturacaq sayı ilə qiymət qaydasındakı `AvailableSeatLimit` dəyərindən kiçik olanıdır.
- 24 saat ərzində təsdiqlənməyən və ya uçuşu artıq yola düşmüş `Pending` rezervasiyalar avtomatik olaraq `Expired` olur (əsas menyu hər açılanda yoxlanılır) və onların biletləri ləğv edilir.
- Uçuş ləğv edildikdə gözləmədə olan/təsdiqlənmiş rezervasiyaları və biletləri də ləğv edilir.
- Rezervasiya ləğv edildikdə onun biletləri də ləğv edilir.
- Bilet əlavə edildikdə/ləğv edildikdə rezervasiyanın ümumi qiyməti yenilənir.
- Gəlir və satılmış bilet hesabatları yalnız təsdiqlənmiş (`Confirmed`) rezervasiyaların ləğv edilməmiş biletlərini nəzərə alır.

### Oturacaq düzümü

Hər sırada 3 oturacaq var: `A`, `B`, `C`. Əvvəlcə business sıraları, sonra economy sıraları gəlir.

Nümunə: 6 business + 30 economy oturacaqlı təyyarədə `1A`–`2C` business, `3A`–`12C` economy oturacaqlarıdır.

## Quraşdırma

### Tələblər

- .NET 10 SDK
- SQL Server (LocalDB və ya tam versiya)
- Visual Studio 2026 (və ya `dotnet` CLI)

### Bağlantı sətri (connection string)

Bağlantı sətri `FlightReservationSystem.DataAccess/Contexts/FlightReservationSystemDbContext.cs` faylındakı `OnConfiguring` metodundadır:

```
Server=localhost;Database=FlightReservationSystemDb;Trusted_Connection=True;TrustServerCertificate=true;
```

Öz SQL Server-inizə uyğun olaraq `Server` dəyərini dəyişin.

### Verilənlər bazasının yaradılması

Visual Studio → **Package Manager Console** (Default project: `FlightReservationSystem.DataAccess`, Startup project: `FlightReservationSystem.Presentation`):

```
Update-Database
```

və ya CLI ilə:

```
dotnet ef database update --project FlightReservationSystem.DataAccess --startup-project FlightReservationSystem.Presentation
```

### İşə salınma

Startup project olaraq `FlightReservationSystem.Presentation` seçin və işə salın (F5), və ya:

```
dotnet run --project FlightReservationSystem.Presentation
```

## Konsol menyusu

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

Hər bölmədə əlavə etmə, yeniləmə, silmə/ləğv etmə, siyahılama və ID-yə görə axtarış əməliyyatları var. Bundan əlavə, uçuş axtarışı (marşrut, tarix, sinif və qiymət aralığı), boş oturacaq yoxlaması, səhifələnmiş uçuş siyahısı, sərnişinin rezervasiya/biletləri və gəlir hesabatları kimi əməliyyatlar da mövcuddur.

### Nümunə iş axını

1. Hava limanı və təyyarə əlavə edin.
2. Uçuş yaradın.
3. Uçuş üçün Economy və Business qiymət qaydası əlavə edin.
4. Sərnişin əlavə edin.
5. Rezervasiya yaradın (oturacaq + sinif seçərək). Rezervasiya `Pending` statusu ilə başlayır.
6. Rezervasiyanı təsdiqləyin (`Confirm`). Təsdiqlənmiş rezervasiyaya sonradan bilet əlavə etmək olar.
7. Hesabatlar menyusundan gəliri və boş oturacaqları görün.
