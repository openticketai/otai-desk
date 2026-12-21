# OTAI Desk

[![License: LGPL v2.1](https://img.shields.io/badge/License-LGPL_v2.1-blue.svg)](https://www.gnu.org/licenses/lgpl-2.1)

**OTAI Desk is the ticket system: one app for customers and agents. Rights differ; the app does not.**

Handbook: [otaidesk.com/docs/en](https://otaidesk.com/docs/en/) ([Deutsch](https://otaidesk.com/docs/de/)).
Source: https://github.com/openticketai/otai-desk

![Ticket list](assets/screenshots/tickets.png)

![Ticket](assets/screenshots/ticket.png)

## What you get

- Tickets with queue, priority, type, service, state, owner, SLA clocks, and custom fields
- Articles, including internal notes the customer never sees
- Views: saved filters and columns per object, plus a dashboard you assemble yourself
- Knowledge base (FAQ), CMDB, packages, wording overrides
- People, roles, and privileges; three skins per person
- Email in and out, Microsoft 365 by OAuth
- Postgres point-in-time restore, and updates that keep the current Desk up until the new one is healthy

German and English UI. Postgres is the source of record. Valkey caches the wording snapshot. Meilisearch serves search. Caddy is the server. Login is OpenID Connect, Keycloak by default, with LDAP behind it. Desk decides rights: roles carry privileges.

## Try it in two minutes

You need [Docker](https://docs.docker.com/get-docker/).

```bash
git clone https://github.com/openticketai/otai-desk.git
cd otai-desk
docker compose up -d --build
```

Open http://localhost. The first start takes a few minutes.

| Sign in as | Password        | What that person sees                                     |
| ---------- | --------------- | --------------------------------------------------------- |
| `admin`    | `demo-password` | Everything, including Admin                               |
| `agent`    | `demo-password` | Tickets, knowledge, CMDB, own settings                    |
| `employee` | `demo-password` | The same as `agent`; roles carry the rights, not the name |

The `agent` and `employee` roles ship with the same working rights. Only `admin` differs. Rename, split, or restrict them on **Admin → Queues, roles, privileges**.

The three demo people live in the bundled OpenLDAP. Keycloak is at http://localhost/auth/ (user `admin`, password `otai-test-keycloak`) and holds the `otai` realm with the `otai-desk` client. LDAP admin bind is `cn=admin,dc=openticketai,dc=test`.

The first start seeds one organization, one ticket, and the demo people. Passwords in this stack are for a local try only.

If port 80 is in use, copy [`deployment/demo/env.example`](deployment/demo/env.example) to `deployment/demo/.env` and set `DESK_HTTP_PORT` and `AI_STUDIO_DESK_PUBLIC_URL` to the same port (for example `8080` and `http://localhost:8080`), then start again. `./deployment/install.sh` (Linux, macOS) and `.\deployment\install.ps1` (Windows) run the same `docker compose up`.

## Use the ticket system

1. Sign in. You land on the dashboard.
2. **Tickets** lists what you may read. The tabs (`All`, `Open`, `Mine`, `High priority`) are starter views; **New view** saves your own filter, **Configure** chooses the columns.
3. **Create** opens the ticket form. Title and state are required. Classification holds queue, priority, type, service, and your custom fields.
4. A ticket shows its articles, a reply box, SLA clocks, and the field sidebar. **Internal** on a reply keeps the note away from the customer.
5. **Knowledge** holds the FAQ. **Users**, **Organization**, **Attributes**, **Packages**, **Wording**, and the `Admin` pages appear only for people who hold the matching privilege.

The handbook walks through every screen: [User](https://otaidesk.com/docs/en/user/), [Administrator](https://otaidesk.com/docs/en/administrator/), [Developer](https://otaidesk.com/docs/en/developer/).

## Run a server

A server does not use the demo stack.

```bash
cd deployment/production
cp env.example .env      # replace every secret
./start.sh -d --build
```

`start.sh` sizes each service from the machine's RAM and refuses to start while a value is missing. HTTPS and the certificate come from Caddy, so point `AI_STUDIO_DESK_DOMAIN` at the host first. A test machine uses [`deployment/test`](deployment/test). A second machine that only keeps the database files uses [`deployment/backup`](deployment/backup). See [`deployment/README.md`](deployment/README.md).

## Sign-in: Keycloak, OpenID Connect, LDAP

Desk never talks to a directory. It trusts one OpenID Connect issuer, and that issuer usually asks an LDAP or Active Directory server.

```dotenv
AI_STUDIO_DESK_PUBLIC_URL=https://desk.example.com
AI_STUDIO_DESK_OIDC_AUTHORITY=https://desk.example.com/auth/realms/otai
AI_STUDIO_DESK_OIDC_METADATA_ADDRESS=http://keycloak:8080/auth/realms/otai/.well-known/openid-configuration
AI_STUDIO_DESK_OIDC_CLIENT_ID=otai-desk
AI_STUDIO_DESK_OIDC_CLIENT_SECRET=replace-with-the-keycloak-client-secret
```

Compose passes these to the app as `OTAI_DESK_*`. The process stops when the authority, client id, or client secret is missing.

- `AI_STUDIO_DESK_OIDC_AUTHORITY` is what the browser is sent to. It must be the public URL.
- `AI_STUDIO_DESK_OIDC_METADATA_ADDRESS` is what the Desk container fetches. Keep it on the Compose network so a hairpin NAT does not break discovery. Leave it empty when the public authority is reachable from the container.
- The redirect URI is `<public URL>/signin-oidc`. The bundled realm already lists it.

To use Microsoft Entra, Google, or another issuer, register an application there, add `<public URL>/signin-oidc` as a redirect URI, and point the same variables at it. The bundled Keycloak then stays unused.

LDAP sits behind Keycloak as a read-only user federation. The bundled stack ships OpenLDAP (`dc=openticketai,dc=test`, people under `ou=people`, groups under `ou=groups`, mapped on `uid`, `entryUUID`, and `mail`) so the demo works out of the box. For your own directory, change the connection URL, bind DN and password, users DN, and the username and UUID attributes in Keycloak → User federation.

Desk does not read directory groups. The first sign-in creates the person with the `employee` role; an administrator changes the role on **Admin → Users**.

When the provider is down, an admin signs in at `/login/backup` with the backup username and password from **Admin → Auth management**.

Full guide, including the claim and redirect details, environment variables, and troubleshooting: [Sign-in and directory](https://otaidesk.com/docs/en/administrator/identity/).

## Update, back up, restore

```bash
./deployment/update.sh          # builds beside the running Desk, switches when /health answers
docker compose --profile restore run --rm --no-deps restore list
```

The update builds a second Desk on the same Postgres, waits for `/health`, and only then points Caddy at it. If it never answers, the copy is deleted and the current Desk stays. Postgres archives its write-ahead log and takes a base backup once a day; a restore replays to a UTC time and re-applies erased people. Keycloak and LDAP are not in that database. The same commands are **Updates** and **Backups & restore** in Admin.

## Run from source

The app is the ASP.NET Core project in [`src/`](src/) on .NET 11 with Blazor Interactive Server.

```powershell
dotnet run --project src/OtaiDesk.csproj
```

After you change Desk CSS or the shared `otai-lit-ui` package, rebuild the static assets from `src/`:

```powershell
npm install
npm run assets
```

Formatting and analyzer rules are errors. Architecture boundaries are ArchUnitNET tests.

```powershell
dotnet format OtaiDesk.slnx --verify-no-changes
dotnet test OtaiDesk.slnx
```

The HTTP API is at `/api/v1` and takes `Authorization: Bearer $AI_STUDIO_DESK_API_TOKEN`. The ticket provider is `desk` by default; the OTOBO, Znuny, and Zammad adapters fail loud until the connector is wired.

## Documentation

- [Handbook](https://otaidesk.com/docs/en/): user, administrator, developer
- [Feature index](features/INDEX.md): Gherkin scenarios and their xUnit tests ([how to check them](features/README.md))
- [HTTP API](https://otaidesk.com/docs/en/developer/http-api/): endpoints, auth, and the bearer token
- [`deployment/README.md`](deployment/README.md): the four Compose stacks
- [`CONTRIBUTING.md`](CONTRIBUTING.md): how to send a change

## License

OTAI Desk is GNU LGPL-2.1-or-later. See `LICENSE`.

Copyright (C) 2026 Open Ticket AI UG (haftungsbeschränkt)
Viktoriastraße 14, 68165 Mannheim, Germany
https://openticketai.com
