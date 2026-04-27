# Standup Buddy

![badge0](https://img.shields.io/badge/React-18-61dafb?logo=react&logoColor=white) ![badge1](https://img.shields.io/badge/Vite-5-646cff?logo=vite&logoColor=white) ![badge2](https://img.shields.io/badge/TypeScript-5-3178c6?logo=typescript&logoColor=white) ![badge3](https://img.shields.io/badge/.NET-8-512bd4?logo=dotnet&logoColor=white) ![badge4](https://img.shields.io/badge/ASP.NET_Core-8-512bd4?logo=dotnet&logoColor=white)

Async daily standup tool — each member posts yesterday/today/blockers and the team page renders the digest with status badges.

## Architecture

This is a fullstack monorepo:

- **`frontend/`** — React + Vite + Zustand (TypeScript)
- **`backend/`** — C# + ASP.NET Core Web API

Each side has its own README inside its folder with stack-specific instructions.

## Quick start

```bash
# 1. Start the API
cd backend
dotnet run

# 2. In a second terminal, start the web app
cd frontend
npm install && npm run dev
```

The frontend expects the backend to be running on its default port. Adjust `VITE_API_URL` (or the equivalent env variable in `frontend/`) if you change it.

## Project structure

```
standup-buddy-app/
├── backend/         # C# + ASP.NET Core Web API
├── frontend/        # React + Vite + Zustand (TypeScript)
└── README.md        # this file
```

## License

MIT

## Author

Built by [@Edx0n](https://github.com/Edx0n)
