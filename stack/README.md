# Lean WordPress Hosting SaaS – Stack

This stack brings up Traefik v3 (auto-TLS), a panel API container, and a MySQL 8 instance (panel + site DBs). WordPress site containers are provisioned dynamically via script or panel.

Quick start

1) Copy `.env.example` to `.env` and set values (especially `MAIN_DOMAIN`, `ACME_EMAIL`, `MYSQL_ROOT_PASSWORD`, `PANEL_DB_PASSWORD`).
2) Create the `proxy` network if not already present: `docker network create proxy || true`.
3) Bring up the control plane: `docker compose --env-file .env up -d`.
4) Point DNS for `@`, `*`, `api.<MAIN_DOMAIN>`, and `dash.<MAIN_DOMAIN>` to your server IP.
5) Verify `https://dash.<MAIN_DOMAIN>` shows Traefik dashboard and `https://api.<MAIN_DOMAIN>/health` responds.

Provision a site

- Example: `MAIN_DOMAIN=yourbrand.xyz MYSQL_ROOT_PASSWORD=... ./scripts/provision_site.sh demo demo.yourbrand.xyz`.
- Add BYOD: `./scripts/attach_domains.sh demo www.example.com,example.com`.

Backups

- Run nightly (cron or scheduler) with required envs: `DATABASE_HOST=db MYSQL_ROOT_PASSWORD=... ./scripts/backup.sh`.
- Outputs to `/backups/YYYY-MM-DD/` and prunes 7-day old folders.

Notes

- Traefik ACME uses a volume. First run creates `/letsencrypt/acme.json` automatically inside the volume.
- WordPress containers run with resource caps and no-new-privileges.
- The panel container has the Docker socket mounted to create/manage site containers.

