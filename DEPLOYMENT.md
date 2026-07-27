# Deploying to Hostinger VPS with Dokploy (PostgreSQL)

This deploys the whole stack — **PostgreSQL + API + web** — as a single Dokploy **Compose** service,
with GitHub CI/CD (auto-deploy on push) and automatic HTTPS via Dokploy's Traefik + Let's Encrypt.

- **VPS:** `76.13.147.212` (Ubuntu 24.04)
- **Domain:** `coordinq.cloud` → subdomain **`task.coordinq.cloud`** (change everywhere if you prefer another)
- **Compose file used by Dokploy:** [`docker-compose.dokploy.yml`](docker-compose.dokploy.yml)

The design keeps a single public origin: Traefik terminates TLS and routes the subdomain to the `web`
(nginx) container, which serves the SPA and reverse-proxies `/api`, `/scalar`, and `/health` to the
`api` container over the private `internal` network. Postgres is never exposed outside the stack.

---

## 1. Push the code to GitHub

Dokploy pulls from GitHub, so commit the Postgres changes first (run locally):

```bash
git add -A
git commit -m "Switch to PostgreSQL and add Dokploy deployment"
git push -u origin main
```

## 2. DNS — point the subdomain at the VPS

In your DNS provider for `coordinq.cloud` (e.g. Hostinger hPanel → DNS), add an **A record**:

| Type | Name | Value | TTL |
|------|------|-------|-----|
| A | `task` | `76.13.147.212` | default |

Verify it resolves before requesting SSL:

```bash
dig +short task.coordinq.cloud
```

## 3. Install Dokploy on the VPS (skip if already installed)

Check first:

```bash
docker ps --format '{{.Names}}' | grep -i dokploy || echo "Dokploy not installed"
```

If not installed (requires ports 80, 443, 3000 free):

```bash
curl -sSL https://dokploy.com/install.sh | sh
```

Then open **`http://76.13.147.212:3000`** and create the admin account.

## 4. Connect GitHub (for CI/CD)

In Dokploy: **Settings → Git → GitHub → Install GitHub App**, authorize it for the
`electropi-task-manager` repo. (This gives Dokploy webhooks so pushes auto-deploy.)

## 5. Create the Compose service

1. **Create Project** (e.g. "ElectroPi").
2. Inside it, **Create Service → Compose**.
3. **Provider:** GitHub → repo `SHAMMA6/electropi-task-manager`, branch `main`.
4. **Compose Path:** `docker-compose.dokploy.yml`
5. **Environment** tab — add:
   ```
   POSTGRES_PASSWORD=<a-strong-password>
   ```
6. **Deploy.** The first build compiles the API and the SPA, then starts all three containers.

## 6. Domain & SSL

The Traefik labels in `docker-compose.dokploy.yml` already publish `web` on `task.coordinq.cloud`
over HTTPS. Once DNS resolves and the stack is up, Traefik requests a Let's Encrypt certificate
automatically.

> Prefer the UI? Delete the `labels:` block from the compose and instead use Dokploy's
> **Domains** tab on the service: Host `task.coordinq.cloud`, Service `web`, Port `80`,
> HTTPS on, Certificate = Let's Encrypt.

## 7. Enable auto-deploy (CI/CD)

On the service, turn on **Auto Deploy**. Now every `git push` to `main` triggers a rebuild + redeploy
via the GitHub webhook.

## 8. Verify

```bash
curl -I https://task.coordinq.cloud            # SPA (200)
curl    https://task.coordinq.cloud/health     # -> Healthy
```

Open **https://task.coordinq.cloud** (seeded Kanban visible) and **/scalar** for the API docs.

---

## Notes & troubleshooting

- **Migrations & seed** run automatically on API startup (`Database.Migrate()` + `DbSeeder`), so the
  live DB is schema-ready and populated on first boot. SQL retry-on-failure covers Postgres warm-up.
- **Postgres data** persists in the named volume `postgres-data`. Removing the stack keeps the volume
  unless you prune it.
- **Changing the subdomain:** edit the two `Host(...)` labels in `docker-compose.dokploy.yml` and the
  DNS A record, then redeploy.
- **First SSL can take a minute**; if the cert doesn't issue, confirm `dig` resolves to the VPS and
  that ports 80/443 are open (Traefik needs port 80 for the ACME HTTP challenge).
- **Local run** still works with `docker compose up -d --build` (uses `docker-compose.yml`, published on
  `http://localhost:8088`).
