# 🚀 UserReg-API&Client — Full-Stack User Management System

UserReg-API&Client, backend tarafında **Clean Architecture** ve **CQRS** prensipleriyle geliştirilmiş, frontend tarafında ise **Angular Standalone Components** ve dinamik bir **Coverflow/Card Slider** arayüzü sunan modern bir tam yığın (full-stack) kullanıcı yönetim sistemidir.

---

## 📐 Mimari ve Tasarım Desenleri

### Backend (.NET 9 / ASP.NET Core)
* **Clean Architecture:** Katmanlı mimari (`Domain`, `Application`, `Infrastructure`, `UI`) ile bağımlılıkların yönetimi ve gevşek bağlılık (loose coupling).
* **CQRS & MediatR:** Okuma (Query) ve yazma (Command) işlemlerinin ayrıştırılması.
* **Minimal APIs:** Yüksek performanslı ve hafif HTTP uç noktaları.
* **Soft Delete:** Verilerin `Guid` route constraint kullanılarak status-based (mantıksal) silinmesi.
* **Scalar API Reference:** Modern ve interaktif API dokümantasyonu.
* **Tests** Domain katmanı için xUnit ile +25 test. 

### Frontend (Angular 19+)
* **Standalone Components:** Modüler, `NgModule` bağımlılığı olmayan bileşen mimarisi.
* **Dynamic Card Slider / Carousel:** Register, Login, Update ve Listeleme işlemlerini tek bir dinamik görünümde toplayan CSS 3D transform yapısı.
* **Responsive Layout:** Kart içi `overflow-y: auto` ve esnek kutu (`flexbox`) yapılandırması ile taşmasız arayüz.
* **Type-Safe Services:** Angular HttpClient ile tip güvenli servis entegrasyonu.

---

## 🛠️ Kullanılan Teknolojiler

| Alan | Teknolojiler |
| :--- | :--- |
| **Backend** | .NET 10, ASP.NET Core Minimal API, MediatR, Entity Framework Core, Scalar |
| **Frontend** | Angular 21, TypeScript, Bootstrap 5, SCSS |
| **Araçlar** | Visual Studio, VS Code, Git/GitHub |

---

## 📂 Proje Dizin Yapısı

```text
UserReg-API&Client/
├── UserRegSystem/
│   ├── UserRegSystem.Application/   # CQRS Commands/Queries, Interfaces
|   ├── UserRegSystem.Application.Tests/ # Application Layer Tests
│   ├── UserRegSystem.Domain/        # Core Entities & Domain Logic
|   ├── UserRegSystem.Domain.Tests/ # Domain Layer Tests
│   ├── UserRegSystem.Infrastructure/  # Persistence & Repositories
│   └── UserRegSystem.UI/            # Minimal API Endpoints & Middleware
│
└── UserRegClient/
    └── src/app/
        ├── components/              # Standalone Components (Login, Register, List, UI)
        ├── models/                  # TypeScript Interfaces & Models
        └── services/                # API HTTP Services