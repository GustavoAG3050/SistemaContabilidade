# Deploy: Backend (Render) + Frontend (Vercel)

Este guia assume que o código já está no GitHub. Siga a ordem abaixo.

---

## Pré-requisitos locais (desenvolvimento)

Antes de subir, para rodar localmente:

1. Copie `tcc/tcc/Config/db.json.example` para `tcc/tcc/Config/db.json` e preencha sua senha MySQL local.
2. Copie `Front-End/app-config.example.js` para `Front-End/app-config.js` (ou rode `npm run build` na pasta `Front-End`).

---

## Passo A — Banco MySQL no Render

1. Acesse [render.com](https://render.com) e faça login com GitHub.
2. Clique em **New +** → **MySQL**.
3. Configure:
   - **Name:** `sistema-estagio-db` (ou outro nome)
   - **Region:** a mais próxima de você
   - **Plan:** Free (se disponível) ou Starter
4. Clique em **Create Database**.
5. Após criar, copie a **Internal Database URL** (formato `mysql://usuario:senha@host:3306/nomebanco`).
   - Use a URL **interna** no backend hospedado no Render.
   - A URL **externa** serve apenas para testes locais.

---

## Passo B — Backend (Web Service) no Render

1. No dashboard do Render, clique em **New +** → **Web Service**.
2. Conecte o repositório GitHub deste projeto.
3. Configure os campos:

| Campo | Valor |
|-------|-------|
| **Name** | `sistema-estagio-api` (ou outro nome) |
| **Region** | mesma do banco MySQL |
| **Branch** | `main` |
| **Root Directory** | `tcc` |
| **Runtime** | **Docker** |
| **Build Command** | *(deixe vazio)* |
| **Start Command** | *(deixe vazio)* |
| **Plan** | Free |

4. Em **Environment Variables**, adicione:

| Variável | Valor |
|----------|-------|
| `DATABASE_URL` | Internal Database URL do Passo A |
| `Jwt__Key` | string aleatória com pelo menos 32 caracteres |
| `Jwt__Issuer` | `SistemaEstagio` |
| `Jwt__Audience` | `SistemaEstagio` |
| `Jwt__ExpirationMinutes` | `480` |
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `FRONTEND_URL` | `http://localhost` *(atualize após o Passo C)* |

5. Clique em **Create Web Service**.
6. Aguarde o build e anote a URL pública, ex.: `https://sistema-estagio-api.onrender.com`.
7. Teste o Swagger: `https://SEU-BACKEND.onrender.com/swagger`

> **Nota:** No plano Free, o serviço "dorme" após inatividade. O primeiro acesso pode levar ~50 segundos.

---

## Passo C — Frontend na Vercel

1. Acesse [vercel.com](https://vercel.com) e faça login com GitHub.
2. Clique em **Add New Project** e selecione o repositório.
3. Configure:

| Campo | Valor |
|-------|-------|
| **Root Directory** | `Front-End` |
| **Framework Preset** | Other |
| **Build Command** | `npm run build` |
| **Output Directory** | `.` |
| **Install Command** | `npm install` |

4. Em **Environment Variables**, adicione:

| Variável | Valor |
|----------|-------|
| `API_BASE_URL` | `https://SEU-BACKEND.onrender.com/api` |

Substitua `SEU-BACKEND` pela URL real do Passo B (com `/api` no final).

5. Clique em **Deploy**.
6. Após o deploy, anote a URL do frontend, ex.: `https://sistema-estagio.vercel.app`.

---

## Passo D — Atualizar CORS no Render

1. Volte ao Web Service do backend no Render.
2. Em **Environment**, edite `FRONTEND_URL` para a URL real da Vercel:
   ```
   FRONTEND_URL=https://SEU-FRONTEND.vercel.app
   ```
3. Salve — o Render fará redeploy automaticamente.

---

## Passo E — Teste final

1. Abra a URL da Vercel no navegador.
2. Registre um novo usuário.
3. Faça login e acesse o dashboard.
4. Verifique se as operações (clientes, itens, vendas) funcionam.

---

## Resumo das variáveis

### Render (backend)

```
DATABASE_URL=mysql://...
Jwt__Key=<32+ caracteres aleatórios>
Jwt__Issuer=SistemaEstagio
Jwt__Audience=SistemaEstagio
Jwt__ExpirationMinutes=480
ASPNETCORE_ENVIRONMENT=Production
FRONTEND_URL=https://seu-frontend.vercel.app
```

### Vercel (frontend)

```
API_BASE_URL=https://seu-backend.onrender.com/api
```

---

## Checklist rápido

- [ ] MySQL criado no Render; Internal Database URL copiada
- [ ] Web Service Docker com Root Directory `tcc`
- [ ] Variáveis de ambiente do backend configuradas
- [ ] Frontend na Vercel com Root Directory `Front-End`
- [ ] `API_BASE_URL` apontando para o backend
- [ ] `FRONTEND_URL` no Render atualizado com URL da Vercel
- [ ] Login e dashboard testados

---

## Problemas comuns

**Backend não sobe / erro de porta**
- O Dockerfile já escuta na variável `PORT` injetada pelo Render. Não defina porta fixa manualmente.

**Erro de conexão com banco**
- Confirme que `DATABASE_URL` é a URL **interna** do MySQL no Render.
- Verifique se o banco e o Web Service estão na mesma região.

**CORS bloqueado no navegador**
- Confirme que `FRONTEND_URL` no Render é exatamente a URL da Vercel (com `https://`, sem barra no final).

**Frontend chama localhost**
- Confirme que `API_BASE_URL` está definida na Vercel e faça **Redeploy**.

**Plano Free lento**
- Normal no primeiro acesso após inatividade. Aguarde e tente novamente.
