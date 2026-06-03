#!/bin/bash

# Script de backup do MySQL para PetConexao
# Uso: ./backup.sh [backup_path] [retention_days]

set -e

BACKUP_PATH="${1:-.backups}"
RETENTION_DAYS="${2:-7}"
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
BACKUP_FILE="$BACKUP_PATH/petconexao_backup_$TIMESTAMP.sql"

# Configurações MySQL
DB_HOST="${DB_HOST:-localhost}"
DB_PORT="${DB_PORT:-3306}"
DB_NAME="${DB_NAME:-petconexao}"
DB_USER="${DB_USER:-root}"
DB_PASSWORD="${DB_PASSWORD:-}"

echo "🔄 Iniciando backup do banco de dados..."

# Criar diretório se não existir
mkdir -p "$BACKUP_PATH"

# Executar dump
if [ -z "$DB_PASSWORD" ]; then
    mysqldump -h "$DB_HOST" -P "$DB_PORT" -u "$DB_USER" "$DB_NAME" > "$BACKUP_FILE"
else
    mysqldump -h "$DB_HOST" -P "$DB_PORT" -u "$DB_USER" -p"$DB_PASSWORD" "$DB_NAME" > "$BACKUP_FILE"
fi

if [ $? -eq 0 ]; then
    # Comprimir backup
    gzip "$BACKUP_FILE"
    BACKUP_FILE="$BACKUP_FILE.gz"
    FILE_SIZE=$(du -h "$BACKUP_FILE" | cut -f1)
    echo "✅ Backup criado com sucesso: $BACKUP_FILE ($FILE_SIZE)"
    
    # Remover backups antigos
    echo "🗑️ Removendo backups com mais de $RETENTION_DAYS dias..."
    find "$BACKUP_PATH" -name "petconexao_backup_*.sql.gz" -mtime +$RETENTION_DAYS -delete
    echo "✅ Backups antigos removidos"
else
    echo "❌ Erro ao criar backup"
    exit 1
fi

# Log de backup
echo "$(date '+%Y-%m-%d %H:%M:%S') - Backup: $BACKUP_FILE" >> "$BACKUP_PATH/backup.log"
