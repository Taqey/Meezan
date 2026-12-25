# Running the API on a server

Names only. Values never go into git, a command line, an issue or a chat: set them as environment variables on the server. `__` in a name is `:` in the code.

Outside `ASPNETCORE_ENVIRONMENT=Local` the API checks this list before anything else. If one is missing it does not start, and the message names every missing one. It never falls back to a default.

## Required

| Name | What it is |
| :-- | :-- |
| `MeezanStorage__Sql` | Connection string of the new SQL Server database |
| `MeezanStorage__Mongo` | Connection string of MongoDB |
| `MeezanStorage__MongoDatabase` | Name of the MongoDB database |
| `MeezanStorage__Redis` | Address of Redis, or the word `none` for memory only. With `none`, run one instance only: two would show each other's old answers |
| `MeezanStorage__AllowRemoteHosts` | `true` when a database is on another machine, otherwise `false`. With `false` the API refuses a remote host |
| `Session__SigningKey` | At least 32 random bytes in base64. Changing it ends every access token |
| `Smtp__Host` | Mail server for the codes |
| `Smtp__Port` | |
| `Smtp__From` | Sender's address |
| `Smtp__Username` | |
| `Smtp__Password` | |
| `Cors__Origins` | Website and admin addresses, one variable each: `Cors__Origins__0`, `Cors__Origins__1` |
| `Files__Folder` | Folder for uploaded Shariah reports, outside the deployed folder so a deploy does not delete it |

## Optional, with the value used when it is not set

| Name | Value |
| :-- | :-- |
| `Smtp__EnableSsl` | `true` |
| `Session__AccessMinutes`, `Session__RefreshDays` | 15, 60 |
| `Google__ClientIds__0` | Not set, and Google sign-in is off. The web client id of the Google project, the same one the app is built with |
| `RateLimits__PerMinute`, `RateLimits__AuthPerMinute` | 300, 20 for each address |

The settings of the old API (`ConnectionStrings`, `Jwt`, `Admin`, `Redis`, `Funds`) are no longer read.

## Order

1. Back up the old database. Nothing here deletes it: the new tables have their own schemas and can live in the same database beside the old ones.
2. Copy `tools/deploy/server.env.example` to a folder outside the repository and fill it in. Then `tools/deploy/deploy.ps1 -Settings <file> -Step check`, `database` (new schema and the market of this machine, no accounts), `package`, `backup` (the files that run now) and `site`. The package carries the settings to the server in its `web.config`.
3. Move accounts with `backend/tools/Meezan.Migrate`. It only counts unless it is told to write; see `--help`.
4. Set the required names, then start the API. It also refuses to start when the database misses a migration.
5. Turn jobs on one at a time in `PUT /api/v1/admin/jobs/{name}`. Every job is off at first.

## Constants of the tools

`backend/tools/sql/tool-rates.sql` adds the constants the decision tools name (certificate, treasury bills, currencies, school fees) to a database that already runs. It adds only the missing rows and never changes one the admin set, so it can run twice. A new database gets them from `Meezan.Seed`.

```powershell
sqlcmd -S localhost -E -C -d MeezanDev -b -i backend\tools\sql\tool-rates.sql
```

On the server use the same file with the server's own login, given by the environment (`SQLCMDSERVER`, `SQLCMDDBNAME`, `SQLCMDUSER`, `SQLCMDPASSWORD`), never on the command line. Then restart the API, or save any rate in `PUT /api/v1/admin/reference/assumptions/{key}`: both empty the cache, which otherwise keeps the old answer for up to an hour. Until the file runs, the tools ask for these numbers instead. They go stale: bills after each auction, currencies every day, certificates after a Central Bank meeting.

An admin is an account with the role `Admin`. `Meezan.Migrate` moves roles from the old database; the API has no way to make the first admin by itself.
