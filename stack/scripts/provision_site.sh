#!/usr/bin/env bash
set -euo pipefail

# Provision a new WordPress site container + DB and Traefik routing
# Usage: provision_site.sh <slug> <primary_host> [extra_host1,extra_host2,...]

slug=${1:?slug required}
primary_host=${2:?primary host required}
extra_csv=${3:-}

main_domain=${MAIN_DOMAIN:-}
db_host=${DATABASE_HOST:-db}
db_root_pass=${MYSQL_ROOT_PASSWORD:?MYSQL_ROOT_PASSWORD env required}
panel_db_user=${DATABASE_USER:-panel}

if [[ -z "${main_domain}" ]]; then
  echo "MAIN_DOMAIN env not set" >&2
  exit 1
fi

hosts=("${primary_host}")
IFS=',' read -ra extras <<< "${extra_csv}"
for h in "${extras[@]:-}"; do
  [[ -n "$h" ]] && hosts+=("$h")
done

db_name="wp_${slug}"
db_user="u_${slug}"
db_pass=$(openssl rand -hex 16)

echo "[+] Creating MySQL DB and user for ${slug}"
mysql -h "${db_host}" -u root -p"${db_root_pass}" <<SQL
CREATE DATABASE IF NOT EXISTS \`${db_name}\` CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
CREATE USER IF NOT EXISTS '${db_user}'@'%' IDENTIFIED BY '${db_pass}';
GRANT ALL PRIVILEGES ON \`${db_name}\`.* TO '${db_user}'@'%';
FLUSH PRIVILEGES;
SQL

vol="wp_${slug}_data"
echo "[+] Ensuring volume ${vol}"
docker volume create "${vol}" >/dev/null

echo "[+] Launching WordPress container wp-${slug}"
host_rule=""
for h in "${hosts[@]}"; do
  if [[ -z "${host_rule}" ]]; then
    host_rule="Host(\`${h}\`)"
  else
    host_rule="${host_rule} || Host(\`${h}\`)"
  fi
done

docker run -d --restart unless-stopped \
  --name "wp-${slug}" \
  --network proxy \
  --cpus=0.5 --memory=512m --pids-limit=256 \
  --security-opt no-new-privileges:true \
  -e WORDPRESS_DB_HOST="${db_host}:3306" \
  -e WORDPRESS_DB_USER="${db_user}" \
  -e WORDPRESS_DB_PASSWORD="${db_pass}" \
  -e WORDPRESS_DB_NAME="${db_name}" \
  -v "${vol}:/var/www/html" \
  --label traefik.enable=true \
  --label traefik.docker.network=proxy \
  --label "traefik.http.routers.wp-${slug}.rule=${host_rule}" \
  --label traefik.http.routers.wp-${slug}.entrypoints=web,websecure \
  --label traefik.http.routers.wp-${slug}.tls.certresolver=le \
  --label traefik.http.routers.wp-${slug}.middlewares=redirectHttps,secureHeaders \
  --label traefik.http.services.wp-${slug}.loadbalancer.server.port=80 \
  wordpress:6.6-apache

echo "[ok] wp-${slug} provisioned"
echo "DB_NAME=${db_name} DB_USER=${db_user} DB_PASS=${db_pass}"

