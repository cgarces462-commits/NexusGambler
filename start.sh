#!/usr/bin/env bash
set -euo pipefail

PROJECT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
SQL_FILE="$PROJECT_DIR/BaseDatos/casino.sql"
DEFAULT_CONTAINER="sql"
SA_PASS="Cl4ve_Fuerte123"

echo "=== [1/3] Verificando SQL Server en puerto 1433 ==="
if ! command -v docker >/dev/null 2>&1; then
  echo "Error: Docker no está instalado o no está en el PATH."
  exit 1
fi

# Detectar si ya hay un contenedor corriendo en el puerto 1433
CONTAINER_NAME="$(docker ps --filter "publish=1433" --format '{{.Names}}' | head -n 1 || true)"

if [ -n "$CONTAINER_NAME" ]; then
  echo "Contenedor activo detectado en puerto 1433: $CONTAINER_NAME"
elif docker ps -a --format '{{.Names}}' | grep -qx "$DEFAULT_CONTAINER"; then
  CONTAINER_NAME="$DEFAULT_CONTAINER"
  echo "Iniciando contenedor existente: $CONTAINER_NAME..."
  docker start "$CONTAINER_NAME" >/dev/null
else
  CONTAINER_NAME="sql-nexus"
  if ! docker ps -a --format '{{.Names}}' | grep -qx "$CONTAINER_NAME"; then
    echo "Creando contenedor $CONTAINER_NAME..."
    docker run -d --name "$CONTAINER_NAME" \
      -e "ACCEPT_EULA=Y" \
      -e "MSSQL_SA_PASSWORD=$SA_PASS" \
      -p 1433:1433 \
      mcr.microsoft.com/mssql/server:2022-latest >/dev/null
  else
    echo "Iniciando contenedor $CONTAINER_NAME..."
    docker start "$CONTAINER_NAME" >/dev/null
  fi
fi

echo "Esperando a que SQL Server acepte conexiones..."
SQLCMD=""
for i in $(seq 1 30); do
  if docker exec "$CONTAINER_NAME" test -x /opt/mssql-tools18/bin/sqlcmd 2>/dev/null; then
    SQLCMD="/opt/mssql-tools18/bin/sqlcmd"
  elif docker exec "$CONTAINER_NAME" test -x /opt/mssql-tools/bin/sqlcmd 2>/dev/null; then
    SQLCMD="/opt/mssql-tools/bin/sqlcmd"
  fi

  if [ -n "$SQLCMD" ] && docker exec "$CONTAINER_NAME" "$SQLCMD" -S localhost -U sa -P "$SA_PASS" -C -Q "SELECT 1" >/dev/null 2>&1; then
    echo "SQL Server listo."
    break
  fi

  if [ "$i" -eq 30 ]; then
    echo "Error: SQL Server no respondió a tiempo."
    exit 1
  fi
  sleep 2
done

echo "=== [2/3] Ejecutando script casino.sql ==="
docker exec -i "$CONTAINER_NAME" "$SQLCMD" -S localhost -U sa -P "$SA_PASS" -C < "$SQL_FILE"
echo "Base de datos NexusGambler actualizada."

echo "=== [3/3] Iniciando NexusGamblerWeb ==="
cd "$PROJECT_DIR"
exec dotnet run --project Vista/NexusGamblerWeb
