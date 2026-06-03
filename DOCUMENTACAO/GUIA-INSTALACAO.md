# 🚀 GUIA DE INSTALAÇÃO

## 1. REQUISITOS DO SISTEMA

### Hardware Mínimo
- CPU: 2 cores
- RAM: 4GB
- Armazenamento: 20GB SSD
- Conexão: Internet

### Software Necessário
- .NET 6.0 SDK ou superior
- Node.js 16+ (opcional, para tooling)
- MySQL 8.0+
- Redis 7.0+
- Docker 20.10+ (recomendado)
- Docker Compose 1.29+

---

## 2. INSTALAÇÃO LOCAL (Com Docker)

### Passo 1: Clonar Repositório
```bash
git clone https://github.com/seu-repo/petconexao.git
cd petconexao
```

### Passo 2: Configurar Variáveis de Ambiente
```bash
# Copiar arquivo de exemplo
cp .env.example .env

# Editar com suas configurações
nano .env
```

**Variáveis Necessárias**:
```env
MYSQL_ROOT_PASSWORD=seu_password
MYSQL_DATABASE=petconexao
REDIS_PASSWORD=seu_redis_password
JWT_SECRET=sua_chave_secreta_super_segura
JWT_EXPIRY=30
RECAPTCHA_SECRET_KEY=sua_chave_recaptcha
```

### Passo 3: Iniciar Services com Docker Compose
```bash
docker-compose up -d

# Verificar status
docker-compose ps
```

### Passo 4: Executar Migrations
```bash
# Dentro do container ou localmente
cd PetConexaoAPI
dotnet ef database update

# Ou com seed
dotnet ef database update -c PetConexaoContext --seed
```

### Passo 5: Acessar Aplicação
- Frontend: http://localhost:3000
- Backend: http://localhost:5000
- API Docs: http://localhost:5000/swagger

---

## 3. INSTALAÇÃO EM SERVIDOR (Linux Ubuntu 20.04+)

### Passo 1: Atualizar Sistema
```bash
sudo apt update && sudo apt upgrade -y
```

### Passo 2: Instalar .NET 6.0
```bash
wget https://dot.net/v1/dotnet-install.sh
chmod +x dotnet-install.sh
./dotnet-install.sh -c 6.0
```

### Passo 3: Instalar MySQL
```bash
sudo apt install mysql-server -y
sudo mysql_secure_installation
```

### Passo 4: Instalar Redis
```bash
sudo apt install redis-server -y
sudo systemctl enable redis-server
```

### Passo 5: Clonar e Configurar Aplicação
```bash
git clone https://github.com/seu-repo/petconexao.git
cd petconexao

# Copiar arquivo env
cp .env.example .env
nano .env  # Editar configurações
```

### Passo 6: Build da Aplicação
```bash
cd PetConexaoAPI
dotnet build -c Release
dotnet publish -c Release -o /var/www/petconexao

# Executar migrations
dotnet ef database update
```

### Passo 7: Configurar Systemd Service
```bash
sudo nano /etc/systemd/system/petconexao.service
```

**Conteúdo**:
```ini
[Unit]
Description=PetConexao API
After=network.target

[Service]
Type=notify
User=www-data
WorkingDirectory=/var/www/petconexao
ExecStart=/usr/bin/dotnet /var/www/petconexao/PetConexaoAPI.dll
Restart=always
RestartSec=10

[Install]
WantedBy=multi-user.target
```

### Passo 8: Ativar Service
```bash
sudo systemctl daemon-reload
sudo systemctl enable petconexao
sudo systemctl start petconexao
sudo systemctl status petconexao
```

### Passo 9: Configurar Nginx Reverse Proxy
```bash
sudo nano /etc/nginx/sites-available/petconexao
```

**Conteúdo**:
```nginx
upstream petconexao {
    server localhost:5000;
}

server {
    listen 80;
    server_name seu-dominio.com;

    location / {
        proxy_pass http://petconexao;
        proxy_http_version 1.1;
        proxy_set_header Upgrade $http_upgrade;
        proxy_set_header Connection keep-alive;
        proxy_set_header Host $host;
    }
}
```

### Passo 10: Ativar Site
```bash
sudo ln -s /etc/nginx/sites-available/petconexao /etc/nginx/sites-enabled/
sudo nginx -t
sudo systemctl restart nginx
```

### Passo 11: Configurar SSL (Let's Encrypt)
```bash
sudo apt install certbot python3-certbot-nginx -y
sudo certbot --nginx -d seu-dominio.com
```

---

## 4. CONFIGURAÇÃO EM KUBERNETES

### Pré-requisitos
- Kubectl configurado
- Cluster Kubernetes ativo
- Helm instalado (opcional)

### Passo 1: Build da Imagem Docker
```bash
docker build -t seu-registry/petconexao:v2.1 .
docker push seu-registry/petconexao:v2.1
```

### Passo 2: Aplicar Configurações
```bash
# ConfigMaps e Secrets
kubectl apply -f k8s/configmap-secret.yaml

# MySQL StatefulSet
kubectl apply -f k8s/mysql-redis.yaml

# PetConexao Deployment
kubectl apply -f k8s/deployment.yaml

# Ingress e Network Policies
kubectl apply -f k8s/ingress-network-policy.yaml
```

### Passo 3: Verificar Deploy
```bash
kubectl get pods
kubectl get svc
kubectl logs -f deployment/petconexao
```

---

## 5. VERIFICAR INSTALAÇÃO

### Testes de Conectividade
```bash
# Backend
curl http://localhost:5000/health

# Frontend
curl http://localhost:3000

# MySQL
mysql -h localhost -u root -p

# Redis
redis-cli ping
```

### Testes de Aplicação
```bash
# Login
curl -X POST http://localhost:5000/api/v1/usuarios/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@test.com","senha":"Pass@123"}'

# Buscar Cuidadores
curl http://localhost:5000/api/v1/cuidadores/listar
```

---

## 6. TROUBLESHOOTING

### Problema: "Connection refused" no MySQL
**Solução**:
```bash
sudo systemctl restart mysql
# Verificar status
sudo systemctl status mysql
```

### Problema: Redis timeout
**Solução**:
```bash
sudo systemctl restart redis-server
redis-cli ping  # Deve responder PONG
```

### Problema: Porta 5000 em uso
**Solução**:
```bash
# Encontrar processo
lsof -i :5000
# Matar processo
kill -9 PID

# Ou usar porta diferente
export PORT=5001
dotnet run --urls="http://localhost:5001"
```

---

## 7. MONITORAMENTO PÓS-INSTALAÇÃO

### Ver Logs
```bash
# Backend
sudo journalctl -u petconexao -f

# Docker
docker-compose logs -f petconexao-api

# Kubernetes
kubectl logs -f deployment/petconexao
```

### Métricas
```bash
# Health Check
curl http://localhost:5000/health

# Prometheus metrics (se configurado)
curl http://localhost:5000/metrics
```

---

## 8. BACKUP E RECUPERAÇÃO

### Backup Automático
```bash
# Script de backup
chmod +x scripts/backup.sh
./scripts/backup.sh

# Restaurar
./scripts/restore.sh backup-file.sql
```

---

**Próxima seção**: [GUIA-USUARIO.md](GUIA-USUARIO.md)
