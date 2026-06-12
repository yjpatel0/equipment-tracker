# Equipment Inventory Tracker

A small full-stack project: **Angular front-end + C#/.NET Web API back-end**, built to directly
match the skills required for the Price Industries "Full Stack Developer" posting
(Angular, C#/.NET, REST APIs, microservice-style structure, NoSQL-ready).

This is a REAL, runnable starter project — not a mockup. Follow the steps below,
push it to your GitHub, and you'll have genuine project experience to talk about
in interviews and list on your resume.

---

## 1. Prerequisites (install these first)

- **.NET 8 SDK** — https://dotnet.microsoft.com/download
- **Node.js 20+** and npm — https://nodejs.org
- **Angular CLI** — after Node is installed, run: `npm install -g @angular/cli`
- (Optional, for stretch goal) **MongoDB Community Edition** or a free MongoDB Atlas account

---

## 2. Running the backend (.NET Web API)

```bash
cd backend/EquipmentApi
dotnet restore
dotnet run
```

This starts the API, usually at `https://localhost:5001`.
Open `https://localhost:5001/swagger` in your browser — you should see an
interactive API explorer (Swagger UI) listing all the Equipment endpoints:

- `GET /api/equipment` — list all equipment (supports `?status=Active`)
- `GET /api/equipment/{id}` — get one item
- `POST /api/equipment` — create new equipment
- `PUT /api/equipment/{id}` — update equipment
- `DELETE /api/equipment/{id}` — delete equipment

---

## 3. Running the frontend (Angular)

The `frontend/src/app` folder contains the core files for an Angular standalone
component setup. To get a full Angular project running:

```bash
# From the frontend/ directory, create a new Angular app (only needed once)
ng new equipment-tracker-ui --routing=true --style=css --standalone

# Then copy these files into the generated project, replacing the defaults:
#   src/app/models/equipment.model.ts
#   src/app/services/equipment.service.ts
#   src/app/equipment-list/  (the whole folder)

# Add HttpClient support in src/app/app.config.ts:
#   import { provideHttpClient } from '@angular/common/http';
#   add provideHttpClient() to the providers array

# Then update src/app/app.component.html to include:
#   <app-equipment-list></app-equipment-list>
# and import EquipmentListComponent in app.component.ts

cd equipment-tracker-ui
ng serve
```

Visit `http://localhost:4200` — you should see the Equipment Inventory Tracker UI,
pulling live data from your .NET API.

---

## 4. Suggested build plan (2–3 evenings)

**Evening 1 — Backend**
- Get the .NET API running locally
- Test all endpoints in Swagger
- Add one new field to `Equipment` (e.g. `Manufacturer`) and update the controller —
  this alone teaches you the core C#/.NET request/response flow

**Evening 2 — Frontend**
- Get the Angular app running and connected to the API
- Confirm you can view, add, and delete equipment from the UI
- Style it a little with your own CSS

**Evening 3 — Stretch goals (optional but valuable)**
- Swap `InMemoryEquipmentService` for a MongoDB-backed `MongoEquipmentService`
  (directly addresses the "NoSQL" bonus skill in the job posting)
- Add a second "microservice" — e.g. a separate small API for "Maintenance Logs"
  that the main API calls, demonstrating microservice-style architecture
- Try using an AI coding assistant (Claude, Copilot, etc.) for one feature —
  this is literally what Price's posting asks for, and gives you a real story
  to tell about your AI-assisted workflow

---

## 5. Push to GitHub

```bash
cd equipment-tracker          # the root folder containing backend/ and frontend/
git init
git add .
git commit -m "Initial commit: Angular + .NET equipment inventory tracker"
git branch -M main
git remote add origin https://github.com/yjpatel0/equipment-tracker.git
git push -u origin main
```

---

## 6. How to describe this on your resume

Once it's running and pushed to GitHub, here's a project entry you can
**honestly** add to your resume:

> **Equipment Inventory Tracker** | Angular, C#/.NET, ASP.NET Core Web API, REST APIs
> - Built a full-stack inventory management application using Angular for the
>   front-end and a C#/.NET Web API back-end, exposing RESTful endpoints for
>   CRUD operations on equipment assets.
> - Designed a service-layer architecture in the API to separate business logic
>   from controllers, supporting future extension to additional data sources
>   (e.g. MongoDB).
> - Implemented filtering, status tracking, and a responsive Angular UI using
>   standalone components, forms, and HTTP client integration.
> - (If completed) Used AI-assisted development tools to accelerate prototyping
>   of new features while validating and refining output manually.

This is real, defensible experience — you built it, you can explain every line,
and it directly addresses the core requirements of the Price Industries posting.

---

## 7. Next steps

Once you've got this running and pushed to GitHub, send me the GitHub link and
I'll update your Price Industries resume to include this project properly —
positioned as recent, hands-on Angular/.NET experience.
