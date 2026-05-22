# 🚀 GUIA RÁPIDO - COMECE AQUI

## 📋 Passo a Passo Completo (5 minutos)

### **PASSO 1: Iniciar o Backend**
```bash
cd c:\Users\szr\Desktop\pim v2\PetConexaoAPI
dotnet run
```
✅ Aguarde: `Application started. Press Ctrl+C to shut down.`

### **PASSO 2: Abrir o Frontend**
Abra o navegador:
```
http://127.0.0.1:5501
```
ou
```
http://127.0.0.1:5501/index.html
```

### **PASSO 3: Fazer Login com Admin**
- **Email:** `admin@petconexao.com.br`
- **Senha:** `Admin@123456789!`

### **PASSO 4: Acessar Dashboard Admin**
Após login, acesse:
```
http://127.0.0.1:5501/dashboard.html
```

---

## 🔍 Dados de Teste Disponíveis

| Função | Email | Senha |
|--------|-------|-------|
| Admin | admin@petconexao.com.br | Admin@123456789! |
| Cuidador | cuidador@example.com | Cuidador@123456 |
| Usuário | usuario@example.com | Senha@123456 |

---

## 📍 URLs Importantes

| Recurso | URL |
|---------|-----|
| Frontend | http://127.0.0.1:5501 |
| Backend API | http://localhost:5000 |
| Dashboard Admin | http://127.0.0.1:5501/dashboard.html |
| Health Check | http://localhost:5000/api/health |
| Swagger API Docs | http://localhost:5000/swagger |

---

## 🆘 Troubleshooting Rápido

### Backend não inicia
```powershell
# Verificar se a porta 5000 está em uso
netstat -ano | findstr :5000

# Se estiver, mate o processo
Get-Process | Where-Object {$_.Id -eq [porta_id]} | Stop-Process
```

### Frontend não carrega
- Verifica se Live Server está rodando (ícone no VS Code)
- Ctrl+Shift+R para hard refresh
- Limpar cache: F12 → DevTools → Cache

### Login não funciona
- Verifica se backend está rodando
- Console (F12) para ver erro específico
- Conta pode ter 5 tentativas bloqueadas (aguarde ou reinicie)

---

## 📚 Documentação Completa

Veja outros arquivos nesta pasta para:
- **01-SETUP-AMBIENTE**: Configurações iniciais
- **03-ARQUITETURA**: Estrutura do projeto
- **03-SEGURANCA**: Implementações de segurança
- **04-TESTES-QA**: Suite de testes
- **05-API-ENDPOINTS**: Documentação de endpoints

---

**Pronto! Você está 100% set para começar!** 🎉
