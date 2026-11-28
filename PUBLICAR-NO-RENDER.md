# Publicar o Controle de Estoque no Render

Escolhi o **Render**: ele roda Docker, e este projeto já tem `Dockerfile`. A Vercel não roda ASP.NET Core de forma nativa, então não serve aqui.
O banco continua no **Neon**. As tabelas são criadas sozinhas na primeira vez que o site sobe.

## 1) Coloque o código no GitHub
1. Crie um repositório **privado** no GitHub.
2. Suba a pasta do projeto (onde está o `PainelBotecos.csproj` e o `Dockerfile`).
3. Não suba `bin/`, `obj/` nem senhas. Um `.gitignore` de .NET resolve (`dotnet new gitignore`).

## 2) Pegue a string do Neon
No painel do Neon, abra o projeto e clique em **Connect**. Copie a string que começa com `postgresql://...`. O sistema aceita esse formato direto.

## 3) Crie o serviço no Render
1. Em render.com: **New +** → **Web Service**.
2. Conecte o GitHub e escolha o repositório.
3. Configure:
   - **Language/Runtime:** Docker (ele acha o `Dockerfile` sozinho)
   - **Region:** a mais próxima do seu banco no Neon
   - **Health Check Path:** `/healthz`
4. Em **Environment Variables**, adicione as chaves da tabela abaixo.
5. Clique em **Create Web Service** e espere o build terminar (alguns minutos).

## 4) Variáveis de ambiente (as "keys")

| Chave | Valor |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `DATABASE_URL` | a string do Neon (`postgresql://...`) |
| `Seed__AdminEmail` | e-mail do administrador |
| `Seed__AdminSenha` | senha forte (mínimo 8 caracteres, com letras e números) |
| `Seed__Admin2Email` | (opcional) e-mail de um segundo acesso |
| `Seed__Admin2Senha` | (opcional) senha do segundo acesso |
| `Seed__RedefinirSenha` | (opcional) `true` só quando quiser forçar uma nova senha |

Dois underlines (`__`) separam as partes do nome. Escreva exatamente assim.

## 5) Primeiro acesso
Abra o endereço `https://seu-servico.onrender.com`, entre com `Seed__AdminEmail` e `Seed__AdminSenha`. Os dois bares são criados automaticamente.

## 6) Trocar e-mail ou senha depois
1. No Render, abra o serviço → **Environment**.
2. Mude `Seed__AdminEmail` e/ou `Seed__AdminSenha`.
3. A senha de um usuário que já existe só muda se `Seed__RedefinirSenha` estiver `true`. Coloque `true`, salve (o Render reinicia sozinho), entre uma vez e volte para `false`.

## 7) Instalar como app (PWA)
Abra o site no celular ou tablet pelo Chrome (Android) ou Safari (iPhone):
- **Android/Chrome:** botão **Instalar app** no card da conta, ou menu ⋮ → Instalar aplicativo.
- **iPhone/Safari:** Compartilhar → **Adicionar à Tela de Início**.

## 8) Problemas comuns

| Sintoma | O que fazer |
|---|---|
| Build falha | Veja o log do deploy. Confira se o `Dockerfile` está na raiz do repositório. |
| `Connection string não configurada` | Falta a chave `DATABASE_URL`, ou ela está com aspas/espaço sobrando. |
| `password authentication failed` | Copie a string do Neon de novo. |
| Não consigo entrar | Confira `Seed__AdminEmail`/`Seed__AdminSenha`. A senha precisa ter pelo menos 8 caracteres, letras e números. |
| Primeiro acesso demora | Em planos gratuitos, serviço e banco "dormem" quando ficam parados e levam alguns segundos para acordar. Confira os limites atuais no site do Render e do Neon. |
| PDF sai sem fonte ou dá erro | O `Dockerfile` já instala a `fontconfig`; refaça o deploy com **Clear build cache**. |

**Segurança:** nunca coloque a string do Neon nem as senhas no código ou no GitHub. Elas ficam só nas variáveis de ambiente.
