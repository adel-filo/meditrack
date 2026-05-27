# MediTrack

MediTrack is a fullstack medicine inventory and order management application built for a healthcare workflow. The goal is to help a care unit manage medicines, stock levels, and medicine orders in a simple and reliable way.

## Features

- Medicine register with name, ATC code, form, strength, current stock and minimum stock
- Add, edit and delete medicines
- Search medicines by name or ATC code
- Filter medicines by form
- Low-stock warning when current stock is below the defined minimum level
- Create orders for a care unit
- Add one or more medicines to an order
- Order status flow: Draft → Sent → Confirmed → Delivered
- Order history per care unit
- Automatic stock update when an order is delivered

## Known limitations

- Authentication and role-based authorization are not implemented.
- Audit logs are not implemented yet.
- The local database is SQLite and is not intended for production use.
- Error messages are simple and could be improved for real healthcare users.
- No deployment pipeline is included.
- The frontend uses a hardcoded local API URL for the demo.
- The UI is intentionally simple and focused on the core flow rather than advanced design.

## What I would improve with more time

- Add authentication and role-based authorization for nurse, pharmacist, and admin users.
- Add audit logging to track who changed medicines, orders, and stock.
- Add notifications for low-stock medicines.
- Add export of order history to CSV or PDF.
- Add optimistic concurrency control for safer stock updates if two users update stock at the same time.
- Add more integration tests for invalid status transitions, medicine validation, and order creation.
- Improve accessibility and keyboard navigation in the frontend.
- Replace SQLite with PostgreSQL or SQL Server for a production-like setup.

## Tech stack

### Backend

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger / OpenAPI

### Frontend

- React
- TypeScript
- Vite
- CSS

## Architecture decisions

I chose ASP.NET Core Web API because it provides a structured and maintainable way to build REST APIs with clear separation between controllers, services, models, DTOs and data access.

The order status logic is placed in `OrderService` instead of directly inside the controller. This keeps the controller thin and makes the business logic easier to test and maintain.

The data model separates medicines, care units, orders and order items. This reflects the real relationship where one care unit can have many orders, and one order can contain multiple medicine rows.

SQLite was used because it is simple to run locally for a this case. In a production environment, I would use PostgreSQL or SQL Server depending on the infrastructure.

React with TypeScript was used for the frontend because it gives type safety and makes the UI easier to maintain as the application grows.

## Main backend structure

```text
MediTrack.Api
├── Controllers
├── Data
├── Dtos
├── Models
└── Services

