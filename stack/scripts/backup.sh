#!/usr/bin/env bash
set -euo pipefail

# Nightly backups: panel DB dump + wp_* DBs + wp_*_data volumes tar

BACKUP_ROOT=${BACKUP_ROOT:-/backups}
DATE=$(date +%F)
DEST="${BACKUP_ROOT}/${DATE}"
DB_HOST=${DATABASE_HOST:-db}
DB_ROOT_PASS=${MYSQL_ROOT_PASSWORD:?MYSQL_ROOT_PASSWORD env required}

mkdir -p "${DEST}"

echo "[+] Dumping panel DB"
mysqldump -h "${DB_HOST}" -u root -p"${DB_ROOT_PASS}" panel \
  | gzip > "${DEST}/panel.sql.gz"

echo "[+] Listing wp_* databases"
mapfile -t WP_DBS < <(mysql -N -h "${DB_HOST}" -u root -p"${DB_ROOT_PASS}" -e "SHOW DATABASES LIKE 'wp\_%';")

for db in "${WP_DBS[@]}"; do
  echo "[+] Dumping ${db}"
  mysqldump -h "${DB_HOST}" -u root -p"${DB_ROOT_PASS}" "${db}" \
    | gzip > "${DEST}/${db}.sql.gz"
done

echo "[+] Archiving wp_*_data volumes"
mapfile -t VOLS < <(docker volume ls --format '{{.Name}}' | grep '^wp_.*_data$' || true)
for v in "${VOLS[@]}"; do
  echo "[+] Backing up volume ${v}"
  docker run --rm -v "${v}:/data" -v "${DEST}:/backup" alpine:3.19 \
    sh -c "cd /data && tar -czf /backup/${v}.tar.gz ."
done

echo "[+] Pruning backups older than 7 days"
find "${BACKUP_ROOT}" -mindepth 1 -maxdepth 1 -type d -mtime +7 -exec rm -rf {} +

echo "[ok] Backups completed to ${DEST}"

