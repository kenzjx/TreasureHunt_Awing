# Treasure Hunt – Fullstack (C# + React TS) + Sqlite

## Run (local dev)

(root)
  docker-compose.yml
  README.md
  Src/
    Api/                 # Backend C# (.NET 9)
      Program.cs
      DTO/
        CreatProblemDto.cs
        ProblemDetailDto.cs
        ProblemSummaryDto.cs
      Models/
        Problem.cs
        Result.cs
        TreasureContext.cs
      Validation/
        CreateProblemValidation
      Treasure.Api.csproj
      Dockerfile
    Web/                 # Frontend React + TS + MUI
      package.json
      tsconfig.json
      vite.config.ts
      index.html
      Dockerfile
      src/
        main.tsx
        types.ts
        App.tsx

Backend:
```bash
cd Api
DOTNET_URLS=http://localhost:5000 dotnet run --urls http://localhost:5000

Fe:
Cd Web
React_URL= http://localhost:5173
run bash: npm run dev

or
Run docker
cd Src run= docker-compose up -d .