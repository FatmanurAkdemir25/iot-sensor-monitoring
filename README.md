# IoT Sensor Monitoring Web API (.NET 10)

Fiziksel bir IoT cihazı olmadan sensör verilerinin (sıcaklık, nem, basınç) simüle edilerek toplandığı, PostgreSQL üzerinde saklandığı, eşik aşımlarının alarmlarla takip edildiği ve Grafana ile gerçek zamanlı izlendiği **.NET 10 Web API + Worker Service** projesidir.

---

## Özellikler

- **Sensör Yönetimi:** Sensör oluşturma, listeleme (aktif/pasif filtreli), güncelleme, silme ve aktif/pasif durum değiştirme.
- **Ölçüm Yönetimi:** Manuel ölçüm ekleme, son ölçümü görüntüleme ve tarih aralığına göre sayfalamalı (paginated) ölçüm geçmişi.
- **Gerçekçi Sensör Simülatörü (Worker Service):** `appsettings.json` üzerinden yapılandırılan aralıkta (varsayılan 5 sn) aktif sensörler için önceki ölçümden kademeli sapma (bounded random walk) ile yeni ölçümler üretir.
- **İstatistikler:** Seçilen tarih aralığında sıcaklık, nem ve basınç için `min`, `max`, `average` ve toplam ölçüm sayısı hesaplama.
- **Eşik Alarmı (API + Grafana):** Yapılandırılabilir eşik değerlerine göre veritabanında `alerts` kaydı oluşturma ve Grafana Alerting kuralları.
- **OpenAPI & Scalar:** Modern OpenAPI dokümantasyonu ve etkileşimli test arayüzü (`/scalar/v1`).
- **Hata Yönetimi & Loglama:** `IExceptionHandler` ile global RFC 7807 `ProblemDetails` yanıtları; API ve Worker genelinde **Serilog** (Console + günlük dosya rotasyonu).
- **Zaman Serisi Veritabanı (PostgreSQL 17 + TimescaleDB):** `sensor_measurements` tablosu `EnableTimescaleDb` migration'ı ile otomatik olarak `measured_at` üzerinden **TimescaleDB Hypertable**'a dönüştürülür (`(id, measured_at)` composite primary key ve `(sensor_id, measured_at)` indeksi ile).
- **Grafana Auto-Provisioning:** TimescaleDB destekli PostgreSQL veri kaynağı, hazır `IoT Sensor Monitoring` dashboard'u ve alerting kuralları Docker ile otomatik yüklenir.
- **xUnit Unit Testleri:** Simülasyon drift mantığı, istatistik hesaplamaları, eşik/alarm değerlendirme ve servis kuralları için birim testleri.

---

## Mimari (Clean Architecture)

Proje **Clean Architecture** prensiplerine uygun olarak katmanlara ayrılmıştır; `IoTSensor.Api` ve `IoTSensor.Worker` ortak `Domain`, `Application` ve `Infrastructure` katmanlarını paylaşır:

```text
IoTSensor/
├── src/
│   ├── IoTSensor.Domain/          # Entities (Sensor, SensorMeasurement, Alert), enums, domain exceptions (bağımsız)
│   ├── IoTSensor.Application/     # DTOs, FluentValidation validators, Options, interfaces & services
│   ├── IoTSensor.Infrastructure/  # EF Core AppDbContext, PostgreSQL configurations, migrations, repositories
│   ├── IoTSensor.Api/             # Thin REST controllers, OpenAPI + Scalar, Serilog, GlobalExceptionHandler
│   └── IoTSensor.Worker/          # BackgroundService (SensorSimulatorWorker), Serilog
├── tests/
│   └── IoTSensor.UnitTests/       # xUnit unit tests (simulation, statistics, alerts, services)
├── grafana/
│   ├── provisioning/              # Auto-provisioned PostgreSQL datasource, dashboard provider & alert rules
│   └── dashboards/                # Exported Grafana dashboard JSON (iot-sensor-monitoring.json)
├── docker-compose.yml             # PostgreSQL, API, Worker, Grafana tek komutla kurulum
├── .env.example                   # Ortam değişkeni şablonu (gerçek şifreler .env içinde tutulur)
├── global.json                    # .NET 10 SDK sabitlemesi
└── AGENTS.md                      # AI asistan mimari ve kodlama kuralları
```

**Bağımlılık Yönü:**
- `Domain` → hiçbir katmana bağlı değildir.
- `Application` → yalnızca `Domain` katmanına bağlıdır.
- `Infrastructure` → `Application` ve `Domain` katmanlarına bağlıdır.
- `Api` ve `Worker` → composition root olarak `Application` ve `Infrastructure` katmanlarını bağlar; controller'lar incedir ve iş mantığı servis katmanındadır.

---

## Kurulum ve Çalıştırma (Docker Compose)

### 1. Gereksinimler
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)
- [.NET 10 SDK](https://dotnet.microsoft.com/) (yerel geliştirme, migration ve testler için)

### 2. Ortam Değişkenlerini Hazırla
`.env.example` dosyasını `.env` olarak kopyala ve kendi şifrelerini belirle (`.env` dosyası `.gitignore` içinde olduğu için Git'e gönderilmez):

```bash
cp .env.example .env
```

### 3. Tüm Sistemi Tek Komutla Ayağa Kaldır
```bash
docker compose up -d --build
```

Bu komut şu 4 servisi sırayla ve sağlık kontrolleriyle (`healthcheck`) başlatır:
1. **`postgres`** (PostgreSQL 17 + TimescaleDB — port `5432`)
2. **`api`** (.NET 10 Web API — port `5000`, başlangıçta EF Core migration'larını otomatik uygular ve örnek sensörleri ekler)
3. **`worker`** (.NET 10 Worker Service — her 5 saniyede bir aktif sensörler için gerçekçi ölçümler üretir)
4. **`grafana`** (Grafana 11 — port `3000`, PostgreSQL veri kaynağı, dashboard ve alert kuralları otomatik yüklenir)

Logları izlemek için:
```bash
docker compose logs -f api worker
```

Sistemi durdurmak için:
```bash
docker compose down
```

---

## Erişim Adresleri

| Servis | Adres | Açıklama |
|---|---|---|
| **Scalar API UI** | `http://localhost:5000/scalar/v1` | Etkileşimli OpenAPI test arayüzü |
| **OpenAPI JSON** | `http://localhost:5000/openapi/v1.json` | OpenAPI v1 şeması |
| **API Health** | `http://localhost:5000/health` | API & PostgreSQL bağlantı durumu |
| **Grafana** | `http://localhost:3000` | Kullanıcı adı/şifre `.env` dosyasındaki `GF_SECURITY_ADMIN_USER` / `GF_SECURITY_ADMIN_PASSWORD` |

Grafana'ya giriş yaptıktan sonra **Dashboards → IoT Monitoring → IoT Sensor Monitoring** yolundan canlı izleme ekranına, **Alerting → Alert rules** yolundan ise tanımlı alarm kurallarına (`High Sensor Temperature (> 40°C)` ve `High Sensor Humidity (> 90%)`) ulaşabilirsin.

---

## API Endpoint Özeti

### Sensörler (`/api/sensors`)
- `GET /api/sensors?isActive=true|false` — Sensörleri listele
- `GET /api/sensors/{id}` — Tek sensör detayı
- `POST /api/sensors` — Yeni sensör oluştur
- `PUT /api/sensors/{id}` — Sensörü güncelle
- `PATCH /api/sensors/{id}/status` — Sensörü aktif/pasif yap (`{ "isActive": false }`)
- `DELETE /api/sensors/{id}` — Sensörü sil

### Ölçümler ve İstatistikler (`/api/sensors/{sensorId}`)
- `POST /api/sensors/{sensorId}/measurements` — Manuel ölçüm ekle (eşik aşımı varsa otomatik alarm kaydı oluşturur)
- `GET /api/sensors/{sensorId}/measurements/latest` — Sensörün son ölçümü
- `GET /api/sensors/{sensorId}/measurements?from=&to=&page=1&pageSize=20` — Tarih aralığına göre sayfalamalı ölçüm geçmişi
- `GET /api/sensors/{sensorId}/statistics?from=&to=` — Sıcaklık, nem ve basınç için min/max/avg ve toplam ölçüm sayısı

### Alarmlar (`/api/alerts`)
- `GET /api/alerts?sensorId=&isAcknowledged=&page=1&pageSize=20` — Eşik alarmlarını listele
- `PATCH /api/alerts/{alertId}/acknowledge` — Alarmı onaylandı olarak işaretle

---

## EF Core Migration Komutları

Yeni bir migration eklemek için:
```bash
dotnet ef migrations add <MigrationName> \
  --project src/IoTSensor.Infrastructure \
  --startup-project src/IoTSensor.Api \
  --output-dir Persistence/Migrations
```

Veritabanını yerel PostgreSQL üzerinde güncellemek için (önce `ConnectionStrings__DefaultConnection` ortam değişkenini ayarla):
```bash
dotnet ef database update \
  --project src/IoTSensor.Infrastructure \
  --startup-project src/IoTSensor.Api
```

---

## Yapılandırma (`appsettings.json`)

Simülasyon aralığı, değer sınırları ve alarm eşikleri koda gömülmemiştir; `Simulation` ve `AlertThresholds` bölümlerinden `IOptions<T>` ile okunur:
- `Simulation:IntervalSeconds`: Worker simülasyon periyodu (varsayılan `5` saniye)
- `Simulation:Temperature / Humidity / Pressure`: `Min`, `Max`, `InitialMin`, `InitialMax`, `MaxStepDelta`
- `AlertThresholds`: Sıcaklık (`> 35°C` Warning, `> 40°C` Critical, `< 5°C` Warning), nem ve basınç eşikleri

---

## Testler

Tüm xUnit birim testlerini çalıştırmak için:
```bash
dotnet test
```

---

## Ekran Görüntüleri

Docker Compose ile sistemi ayağa kaldırdıktan sonra aşağıdaki ekran görüntülerini `docs/screenshots/` altına ekleyip burada gösterebilirsin:

- **Scalar OpenAPI Arayüzü:** `http://localhost:5000/scalar/v1`
  <!-- ![Scalar API UI](docs/screenshots/scalar-ui.png) -->
- **Grafana IoT Sensor Monitoring Dashboard:** `http://localhost:3000`
  <!-- ![Grafana Dashboard](docs/screenshots/grafana-dashboard.png) -->
- **Grafana Alerting Kuralları:** `http://localhost:3000/alerting/list`
  <!-- ![Grafana Alerting](docs/screenshots/grafana-alerts.png) -->
