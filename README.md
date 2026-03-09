# MyMicroservices

Gerçek projede kullanılabilecek minimal ama doğru yapılandırılmış bir .NET 8 mikroservis örneği.
![banner](./baner.jpg)

## Repo Yapısı

```
MyMicroservices/
├── MyMicroservices.sln
├── src/
│   ├── SharedKernel/               # Ortak kod — her servis buraya referans verir
│   │   ├── Logging/
│   │   │   ├── IAppLogger.cs       # Logging soyutlaması (interface)
│   │   │   ├── NLogAppLogger.cs    # NLog implementasyonu
│   │   │   └── NLogFactory.cs      # NLog yapılandırma fabrikası
│   │   └── Extensions/
│   │       └── ServiceCollectionExtensions.cs   # DI helper
│   │
│   ├── OrderService/               # REST API Microservice (ASP.NET Core)
│   │   ├── Controllers/
│   │   │   └── OrdersController.cs # GET / POST endpointleri
│   │   ├── Models/
│   │   │   └── Order.cs            # Domain modeli
│   │   ├── Services/
│   │   │   ├── IOrderService.cs    # Servis arayüzü
│   │   │   └── OrderManager.cs     # İş mantığı
│   │   └── Program.cs
│   │
│   └── WorkerService/              # BackgroundService (periyodik job)
│       ├── Config/
│       │   └── WorkerSettings.cs   # appsettings mapping
│       ├── Jobs/
│       │   └── OrderSyncJob.cs     # HTTP ile OrderService'e bağlanan iş
│       ├── PeriodicWorker.cs       # BackgroundService implementasyonu
│       ├── Program.cs
│       └── appsettings.json
```

## Nasıl Çalışır?

### OrderService (port 5000)
```bash
cd src/OrderService
dotnet run
# Swagger: http://localhost:5000/swagger
```

### WorkerService
```bash
cd src/WorkerService
dotnet run
# Her 30 saniyede bir OrderService'e istek atar
```

## Mimari Kararlar

| Karar | Neden |
|---|---|
| `SharedKernel` ayrı proje | Logging kodu her serviste tekrarlanmasın |
| `IAppLogger` interface | NLog'u doğrudan inject etmek yerine soyutlama kullan |
| `BackgroundService` | .NET'in resmi hosted service altyapısı, graceful shutdown destekler |
| `WorkerSettings` Options pattern | Magic string yerine tip güvenli config okuma |
| `HttpClient` DI ile inject | Connection pooling, Polly retry eklenebilir |

## İlerisi İçin

- `Polly` ekleyerek HTTP retry policy
- `FluentValidation` ile request doğrulama  
- `Docker Compose` ile servisleri birlikte ayağa kaldırma
- `Health Checks` endpoint
