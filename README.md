# Virtual Manager

A personal manager built with ASP.NET Core MVC. It groups your **tasks** and your **money** under *ecosystems* (areas of
life or projects) and shows the overall picture on a dashboard. The interface is in Romanian.

![Dashboard](docs/dashboard.png)

<details>
<summary>Tasks page</summary>

![Tasks](docs/activities.png)

</details>

## Features

- **Accounts and roles** with ASP.NET Core Identity: register, login, lockout after repeated failures, and an admin page
  that lists the users.
- **Private data.** Each user sees only their own ecosystems, tasks and transactions.
- **Ecosystems, tasks and transactions** with full create, read, update and delete. Tasks have a status and an effort in
  hours; transactions are income or expenses in RON.
- **Dashboard** with active tasks, balance, this month's expenses, expenses per ecosystem and effort over the last 7 days.

## Tech stack

C# · .NET 8 · ASP.NET Core MVC · Identity · Entity Framework Core 8 · SQLite · Bootstrap · Chart.js · xUnit

## Run it

You need the [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0).

```bash
cd PAW_PROJECT
dotnet run
```

Open <http://localhost:5037> and create an account. The SQLite database is created on the first start.

To get an admin account, set its credentials before starting the app:

```bash
dotnet user-secrets set "Admin:Email" "you@example.com"
dotnet user-secrets set "Admin:Password" "a-password-you-choose"
```

Run the tests from the repository root with `dotnet test`.

## How it is built

```
Controllers → Services → Repositories → EF Core → SQLite
```

Data separation lives in one place, `Data/ApplicationDbContext.cs`. An ecosystem belongs to a user, and EF Core global query
filters add "only the current user's data" to every query. The tests in `PAW_PROJECT.Tests` check that one user cannot
read, change or delete another user's data.

```
├── PAW_PROJECT/          # the web app
│   ├── Controllers/
│   ├── Services/
│   ├── Repositories/
│   ├── Data/             # DbContext, roles and admin seed
│   ├── Models/
│   ├── Migrations/
│   └── Views/
└── PAW_PROJECT.Tests/
```

## Known issues

- There is no email confirmation, and the password rules are relaxed (6 characters, no complexity).
- Tags, intermediate goals and losses exist as database tables, but have no pages yet.
- Status (`0/1/2`) and transaction direction (`1/-1`) are plain numbers; they should be enums.
- The dashboard loads all of the user's rows and adds them up in C#, partly because SQLite cannot sum `decimal` columns.
- Ecosystems created before accounts owned their data have no owner, so they are no longer shown.
- Fonts are loaded from Google Fonts.
