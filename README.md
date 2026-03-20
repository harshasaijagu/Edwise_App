# Edwise App - Quick Start

This workspace contains the Edwise application with:
- `EdWise.Api` - ASP.NET Core backend API
- `edwise-ui` - Vue + Vite frontend

## Prerequisites

- .NET SDK (for backend)
- Node.js + npm (for frontend)

## Project Structure

- `Edwise_App/EdWise.Api` - backend service
- `Edwise_App/edwise-ui` - frontend client

## How To Run

Open two terminals.

### 1) Run Backend

```bash
cd Edwise_App/EdWise.Api
dotnet run
```

Backend runs on:
- `http://localhost:5207`

### 2) Run Frontend

```bash
cd Edwise_App/edwise-ui
npm install
npm run dev
```

Frontend runs on:
- `http://localhost:5173`

## Command Notes (Brief)

- `dotnet run`: builds and starts the backend API in development mode.
- `npm install`: installs frontend dependencies listed in `package.json`.
- `npm run dev`: starts the Vite development server with hot reload.

## Optional: Free Busy Ports Before Starting

If you see port-in-use errors, stop processes on expected dev ports:

```bash
for p in 5207 7239 5173; do
  pid=$(lsof -ti tcp:$p 2>/dev/null || true)
  [ -n "$pid" ] && kill -9 $pid && echo "killed $p ($pid)" || echo "port $p free"
done
```
