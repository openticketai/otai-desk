# Desk Compose stacks

`include` pulls the shared services from [`compose.yaml`](compose.yaml). Each directory sets its own project name and only the settings that differ. `extends` is for one service copying another. This stack is one project with a few overrides, so `include` is the fit.

| Directory                  | What it runs                                                                                                          |
| -------------------------- | --------------------------------------------------------------------------------------------------------------------- |
| [`demo`](demo)             | Local try-it. HTTP, demo passwords, demo people, Keycloak dev mode. `docker compose up` from `otai-desk` starts this. |
| [`test`](test)             | Same shape as production, with less memory, demo people, and HTTP on port 8080. Keycloak uses Postgres.               |
| [`production`](production) | The server. HTTPS, required passwords, no demo people. Memory caps are a share of that machine's RAM.                 |
| [`backup`](backup)         | A second machine for the database files. Desk stays off. Postgres takes most of that machine's RAM.                   |

From `demo` or `test`:

```bash
cp env.example .env
docker compose up -d --build
```

Postgres prepares its backup directories, and Keycloak writes its realm file, in an init container before the main process starts. Use `docker compose up`. `docker compose start` does not run those init containers again. The bundled Keycloak login uses the OTAI Desk theme: purple page, Desk logo, same sign-in form.

Production and the backup server refuse to start until `.env` replaces the empty values. Create the host directories named in that file first.

From `deployment/production`, `./start.sh -d --build` reads the host RAM and starts the stack. One Postgres, one Desk, and one Keycloak share that RAM. CPU is not capped, so a busy service can use cores the others are not using. After you add RAM to the machine, run `./start.sh -d` again. There is no second copy of Desk to scale out.

A backup host runs `sh ../size-host.sh --write --backup` from `deployment/backup` before `docker compose --profile serve up -d`.

The backup server is not a live replica. Copy `pgdata`, `pgwal`, and `pgbackups` from production onto its directories, then:

```bash
docker compose --profile restore run --rm restore list
docker compose --profile restore run --rm restore 2026-11-16T01:30:00Z
docker compose --profile serve up -d
```

Stop Postgres before a restore if it is already running. Valkey is a cache. Do not copy it.
