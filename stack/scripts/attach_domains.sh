#!/usr/bin/env bash
set -euo pipefail

# Update Traefik host labels for an existing site container
# Usage: attach_domains.sh <slug> <primary_host> [extra_host1,extra_host2,...]

slug=${1:?slug required}
primary_host=${2:?primary host required}
extra_csv=${3:-}

hosts=("${primary_host}")
IFS=',' read -ra extras <<< "${extra_csv}"
for h in "${extras[@]:-}"; do
  [[ -n "$h" ]] && hosts+=("$h")
done

container="wp-${slug}"
if ! docker ps --format '{{.Names}}' | grep -q "^${container}$"; then
  echo "container ${container} not found" >&2
  exit 1
fi

host_rule=""
for h in "${hosts[@]}"; do
  if [[ -z "${host_rule}" ]]; then
    host_rule="Host(\`${h}\`)"
  else
    host_rule="${host_rule} || Host(\`${h}\`)"
  fi
done

echo "[+] Updating Traefik rule to: ${host_rule}"
docker update \
  --label-rm "traefik.http.routers.wp-${slug}.rule" \
  --label-add "traefik.http.routers.wp-${slug}.rule=${host_rule}" \
  "${container}"

echo "[ok] labels updated for ${container}"

