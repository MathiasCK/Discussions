# 🗣️ Discussions

A server-rendered discussion forum built with ASP.NET Core MVC, EF Core and htmx — threads, replies and cookie authentication, with no SPA framework anywhere.

<!-- TODO: replace with a screenshot of the current UI -->
<img width="1366" alt="Discussions" src="https://github.com/MathiasCK/Discussions/assets/26365473/9a7d6470-ed33-465a-991b-11ce0d935bc3">

## 📖 Overview

Razor views render every page on the server. htmx handles the interactive parts — posting and deleting replies swap HTML fragments in place, so there's no JSON API, no client-side router and no hydration step. The only JavaScript the app ships is ~60 lines of TypeScript for the theme toggle and relative timestamps.

| Concern | Choice |
| --- | --- |
| Server | .NET 11 · ASP.NET Core MVC · C# |
| Data | EF Core 11 · SQLite · migrations |
| Auth | Cookie authentication with claims · BCrypt password hashing |
| Interactivity | htmx 2 — server-rendered partials, no API layer |
| Styling | Tailwind CSS v4 · light & dark themes |
| Front-end build | Bun — Tailwind CLI + TypeScript, wired into `dotnet build` |

## 📁 Project structure

```
Discussions/
├── Controllers/            # 🎯 one controller per route group, thin by design
├── DAL/                    # 🗄️ EF Core context + repositories
│   └── Migrations/         #    generated schema history — committed, not ignored
├── Models/                 # 📦 EF entities: Discussion, Comment, User
├── ViewModels/             # 📝 form shapes carrying their own validation rules
├── Views/                  # 🖼️ Razor views
│   └── Shared/             #    _Layout, _Alerts, _Comment, _Discussion
├── Extensions/             # 🔌 HttpContext.SignInUserAsync — claims in one place
├── Scripts/app.ts          # ⚡ theme toggle, relative times, htmx re-enhancement
├── Styles/app.css          # 🎨 Tailwind v4 source — the only stylesheet
├── wwwroot/                # 🌐 served assets (css/ and js/ are build output)
├── Program.cs              # 🚀 DI, cookie auth, middleware pipeline
├── Discussions.csproj      # ⚙️ MSBuild targets that run the Bun builds
└── package.json            # 📦 Tailwind, TypeScript and htmx
```

`ViewModels/` is deliberately separate from `Models/`: entities describe database tables, view models describe one form each. Controllers bind to view models so a crafted POST can't reach a column the form never showed.

## 🚀 Getting started

### Prerequisites

- [.NET SDK 11](https://dotnet.microsoft.com/download/dotnet/11.0) — check with `dotnet --version`
- [Bun](https://bun.com) 1.2+ — check with `bun --version`

### Run it

```bash
git clone git@github.com:MathiasCK/Discussions.git
cd Discussions
bun install
dotnet run
```

Open [http://localhost:5124](http://localhost:5124).

On first run the app applies its EF Core migrations and seeds six discussions with replies. Your data persists across restarts — seeding only happens against an empty database. Sign up to create an account.

### Develop

```bash
bun run dev
```

Runs three watchers together: Tailwind, TypeScript, and `dotnet watch`. If they ever get tangled, `bun run dev:kill` clears every stray process.

## 🧰 Scripts

| Command | What it does |
| --- | --- |
| `bun run dev` | Tailwind + TypeScript + `dotnet watch`, all three in one terminal |
| `bun run dev:kill` | Kill every dev process (watchers, server, supervisor) |
| `bun run build` | `dotnet build` — also compiles CSS and TypeScript |
| `bun run css:build` | Build `wwwroot/css/app.css` |
| `bun run js:build` | Build `wwwroot/js/app.js` |
| `bun run typecheck` | `tsc --noEmit` |
| `bun run format` | `dotnet format` across the solution |
| `bun run format:check` | Verify formatting without writing — the CI invocation |
| `bun run db:reset` | Delete the SQLite database so the next run reseeds |

## 🏗️ How it fits together

**The front-end build runs inside MSBuild.** `Discussions.csproj` declares three targets that shell out to Bun before compilation, each with `Inputs`/`Outputs` so they're skipped when nothing changed. `dotnet build` produces the CSS and JS — nobody has to remember a second command, and `wwwroot/css/app.css` and `wwwroot/js/` stay gitignored because they're build output, not source.

**htmx keeps the server in charge.** `_Comment.cshtml` is a Razor partial. Posting a reply POSTs the form, the controller returns that partial for `HX-Request` requests, and htmx swaps it into the list. The same endpoints return a redirect for ordinary requests, so every interaction still works with JavaScript disabled.

**Authentication is claims in a signed cookie.** `SignInUserAsync` builds a `ClaimsPrincipal` and hands it to `SignInAsync`; `[Authorize]` guards the controllers and `User.FindFirstValue(...)` identifies the caller. There's no server-side session store, so a restart doesn't sign anyone out.

**Validation lives on the view model.** `[Required]`, `[StringLength]`, `[EmailAddress]` and `[Compare]` are evaluated before the action runs, and failures surface through `ModelState` next to the field that caused them.

## 📄 License

MIT
