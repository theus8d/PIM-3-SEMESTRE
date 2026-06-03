#!/bin/bash

# Script de restore do MySQL para PetConexao
# Uso: ./restore.sh <backup_file>

set -e

if [ -z "$1" ]; then
    echo "❌ Erro: especifique o arquivo de backup"
    echo "Uso: ./restore.sh <backup_file>"
    exit 1
fi

BACKUP_FILE="$1"

if [ ! -f "$BACKUP_FILE" ]; then
    echo "❌ Arquivo de backup não encontrado: $BACKUP_FILE"
    exit 1
fi

# Configurações MySQL
DB_HOST="${DB_HOST:-localhost}"
DB_PORT="${DB_PORT:-3306}"
DB_NAME="${DB_NAME:-petconexao}"
DB_USER="${DB_USER:-root}"
DB_PASSWORD="${DB_PASSWORD:-}"

echo "🔄 Iniciando restore do banco de dados..."
echo "📁 Arquivo: $BACKUP_FILE"
echo "🗄️ Banco: $DB_NAME"

# Verificar se é arquivo comprimido
if [[ "$BACKUP_FILE" == *.gz ]]; then
    echo "📦 Descompactando arquivo..."
    TEMP_FILE=$(mktemp)
    zcat "$BACKUP_FILE" > "$TEMP_FILE"
    RESTORE_FILE="$TEMP_FILE"
else
    RESTORE_FILE="$BACKUP_FILE"
fi

# Criar banco se não existir
echo "✓ Preparando banco de dados..."
if [ -z "$DB_PASSWORD" ]; then
    mysql -h "$DB_HOST" -P "$DB_PORT" -u "$DB_USER" -e "CREATE DATABASE IF NOT EXISTS $DB_NAME;"
else
    mysql -h "$DB_HOST" -P "$DB_PORT" -u "$DB_USER" -p"$DB_PASSWORD" -e "CREATE DATABASE IF NOT EXISTS $DB_NAME;"
fi

# Restaurar dados
echo "⏳ Restaurando dados (isso pode demorar)..."
if [ -z "$DB_PASSWORD" ]; then
    mysql -h "$DB_HOST" -P "$DB_PORT" -u "$DB_USER" "$DB_NAME" < "$RESTORE_FILE"
else
    mysql -h "$DB_HOST" -P "$DB_PORT" -u "$DB_USER" -p"$DB_PASSWORD" "$DB_NAME" < "$RESTORE_FILE"
fi

if [ $? -eq 0 ]; then
    echo "✅ Restore concluído com sucesso!"
    
    # Limpar arquivo temporário se foi criado
    [ -n "$TEMP_FILE" ] && [ "$TEMP_FILE" != "$BACKUP_FILE" ] && rm -f "$TEMP_FILE"
else
    echo "❌ Erro ao restaurar banco de dados"
    [ -n "$TEMP_FILE" ] && [ "$TEMP_FILE" != "$BACKUP_FILE" ] && rm -f "$TEMP_FILE"
    exit 1
fi
