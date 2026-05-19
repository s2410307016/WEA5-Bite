#!/bin/bash
set -e

echo "Waiting for SQL Server..."

until /opt/mssql-tools/bin/sqlcmd -S sqlserver -U sa -P "$MSSQL_SA_PASSWORD" -C -Q "SELECT 1" > /dev/null 2>&1
do
  sleep 2
done

echo "SQL Server is ready."
echo "Running init script..."

/opt/mssql-tools/bin/sqlcmd \
  -S sqlserver \
  -U sa \
  -P "$MSSQL_SA_PASSWORD" \
  -C \
  -i /scripts/01-create-db-and-user.sql

/opt/mssql-tools/bin/sqlcmd \
  -S sqlserver \
  -U sa \
  -P "$MSSQL_SA_PASSWORD" \
  -d biteDB \
  -C \
  -i /scripts/02-create-tables.sql

/opt/mssql-tools/bin/sqlcmd \
  -S sqlserver \
  -U sa \
  -P "$MSSQL_SA_PASSWORD" \
  -d biteDB \
  -C \
  -i /scripts/03-seed-data.sql

echo "Database initialization completed."