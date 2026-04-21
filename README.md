# Truncated Cone Volume Calculator

A modern, pink-themed web application that calculates the volume, slant height, and surface
area of a **truncated cone (frustum)**. Built with **ASP.NET Core on .NET 10** with a
hand-written HTML / CSS / JavaScript front end and a Dockerfile for one-command deployment.

![tech](https://img.shields.io/badge/.NET-10.0-blueviolet) ![docker](https://img.shields.io/badge/docker-ready-ec3088)

## Project Layout

```
TruncatedConeCalculator/
├── Program.cs                     # ASP.NET Core minimal API (web setup + /api/calculate)
├── VolumeCalculator.cs            # Pure math: volume, slant, lateral & total surface area
├── TruncatedConeCalculator.csproj # .NET 10 project file
├── Dockerfile                     # Multi-stage Docker build (SDK -> ASP.NET runtime)
├── .dockerignore
├── .gitignore
├── README.md
├── TermPaper.md                   # Hand-written term paper about this project
└── wwwroot/
    ├── index.html                 # Front-end UI (modern pink theme)
    ├── styles.css                 # Hand-written CSS theme
    └── script.js                  # Calls the /api/calculate endpoint
```

## Run Locally with .NET

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```bash
dotnet run
```

Open the URL printed in the terminal (usually <http://localhost:5000>).

## Run with Docker

Requires Docker.

```bash
docker build -t truncated-cone-calculator .
docker run --rm -p 8080:8080 truncated-cone-calculator
```

Open <http://localhost:8080>.

## Deploy from GitHub

Push this folder to a GitHub repository, then deploy from any host that supports Docker or
.NET — for example:

- **Render** — choose "New Web Service", point at the repo, select *Docker*. The Dockerfile
  is auto-detected and the `PORT` env var is honored.
- **Railway** — "Deploy from GitHub repo", Docker is auto-detected.
- **Fly.io** — `fly launch` will detect the Dockerfile.
- **Azure App Service / Container Apps** — deploy the container image.

> Note: GitHub Pages itself only serves *static* files. Because this app has a C# back end,
> it must be hosted somewhere that can run a server (the options above all do).

## Mathematical Background

The volume of a truncated cone is given by:

> V = (1/3) × π × h × (R² + R·r + r²)

Where:

- **R** is the radius of the larger (bottom) base
- **r** is the radius of the smaller (top) base
- **h** is the perpendicular height between the two bases

The app additionally returns:

- **Slant height:** s = √(h² + (R − r)²)
- **Lateral area:** A_lat = π · (R + r) · s
- **Total surface area:** A_total = A_lat + π·R² + π·r²
