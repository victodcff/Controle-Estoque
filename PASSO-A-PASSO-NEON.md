# Passo a passo: criar o banco no Neon e conectar no Controle de Estoque

O sistema usa **PostgreSQL**. O Neon é só o banco; o site roda onde você hospedar (veja o final).

> Eu não tinha o .NET instalado no ambiente em que gerei o projeto, então **não consegui compilar**. No primeiro `dotnet build`, se aparecer algum erro, copie e me mande que eu corrijo.

---

## 0) O que precisa ter instalado

- **.NET 10 SDK** (`dotnet --version` deve mostrar 10.x). O projeto agora usa `net10.0`.
  - Se você ficou no .NET 8, abra `PainelBotecos.csproj`, troque `net10.0` por `net8.0` e `10.0.*` por `8.0.*` nos pacotes (o suporte ao .NET 8 acaba em novembro de 2026, então prefira o 10).
- **dotnet-ef** (ferramenta de migrations):
  ```
  dotnet tool install --global dotnet-ef --version 10.*
  ```
  (se já tiver, use `dotnet tool update --global dotnet-ef`)

---

## 1) Criar a conta e o projeto no Neon

1. Entre em **neon.com** e crie uma conta (pode ser com Google ou GitHub).
2. Clique para criar um **projeto novo**:
   - **Nome:** `painel-botecos`
   - **Versão do Postgres:** deixe a padrão
   - **Região:** escolha a mais próxima de você (se aparecer **AWS São Paulo**, use essa)
   - **Database:** pode deixar `neondb`
3. Confirme. Em alguns segundos o banco está pronto.

---

## 2) Copiar a connection string

1. No painel do projeto, clique no botão **Connect**.
2. Escolha **Branch** `main`, o **Database** `neondb` e o **Role** `neondb_owner` (os padrões).
3. **Desligue** o toggle **Connection pooling**. Assim você pega a conexão **direta**, que é a indicada pela Neon para rodar migrations. A string com pooling tem `-pooler` no endereço.
4. Copie a string. Ela tem este formato:
   ```
   postgresql://neondb_owner:SENHA@ep-xxxx.regiao.aws.neon.tech/neondb?sslmode=require&channel_binding=require
   ```

O sistema aceita essa string **exatamente como o Neon entrega** (ele converte sozinho para o formato do Npgsql). Se preferir o formato do Npgsql, também funciona:

```
Host=ep-xxxx.regiao.aws.neon.tech;Database=neondb;Username=neondb_owner;Password=SENHA;SSL Mode=Require
```

---

## 3) Colocar a string no projeto (sem expor a senha)

Não coloque a senha no `appsettings.json`, porque ele vai para o Git. Use **user-secrets**, que guarda fora da pasta do projeto.

No terminal, dentro da pasta `PainelBotecos`:

```
dotnet user-secrets set "ConnectionStrings:Default" "COLE_AQUI_A_STRING_DO_NEON"
```

Mantenha as aspas. Para conferir:

```
dotnet user-secrets list
```

---

## 4) Criar as tabelas no Neon

Ainda na pasta do projeto:

```
dotnet restore
dotnet ef migrations add Inicial
dotnet ef database update
```

- `migrations add` cria a pasta `Migrations` com o desenho das tabelas (guarde essa pasta no Git).
- `database update` cria as tabelas no Neon.

Para conferir: no console do Neon, abra **Tables** (ou o **SQL Editor**) e rode:

```sql
select * from "Restaurantes";
```

Ainda estará vazio, porque os dados iniciais entram quando o sistema roda pela primeira vez.

---

## 5) Rodar o sistema

```
dotnet run
```

O terminal mostra o endereço (algo como `http://localhost:5xxx`). Abra no navegador.

Na primeira vez, o sistema cria sozinho:
- os bares **Tô chegando** e **Oh di casa**
- as categorias e os produtos que apareceram nas suas fotos (dá para editar tudo depois)
- os dois usuários de **desenvolvimento** (definidos em `appsettings.Development.json`):

| Acesso | E-mail | Senha |
|---|---|---|
| Admin (dono) | `admin@painel.local` | `Trocar@123` |

Depois de entrar, **troque as senhas** em *seu nome (canto inferior esquerdo) → Alterar senha*.

Todo usuário tem acesso completo (estoque, compras, relatórios e cadastros).

---

## 6) Testar o fluxo

1. Entre como Admin → **Produtos** → defina o **estoque mínimo** de alguns itens.
2. Vá em **Estoque** → escolha o bar → lance **Abastecimento** e **Venda diária** com os botões + e −.
3. Toque no número do estoque para fazer uma **contagem** (o sistema grava o ajuste).
4. Vá em **Compras** → **Sugerir pelo estoque** → **Enviar no WhatsApp**.

---

## 7) Publicar de verdade (resumo)

O Neon guarda os dados. O site precisa de um lugar para rodar. O projeto já tem um `Dockerfile`, então serve Render, Railway, Azure ou qualquer hospedagem que rode Docker. Confira nos sites deles os planos e limites atuais antes de escolher.

Configure estas **variáveis de ambiente** no serviço:

| Variável | Valor |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` |
| `DATABASE_URL` | a string do Neon |
| `Seed__AdminEmail` | e-mail real do dono |
| `Seed__AdminSenha` | uma senha **forte** |
| `Seed__Admin2Email` | (opcional) e-mail do seu pai, também com acesso completo |
| `Seed__Admin2Senha` | (opcional) uma senha forte |

Em produção **não existe senha padrão**: os usuários só são criados com o que você definir nessas variáveis. O endereço `/healthz` serve como health check.

Antes do primeiro deploy, as tabelas precisam existir no Neon: rode o passo 4 na sua máquina apontando para o mesmo banco (ou use um banco de teste e outro de produção, cada um com a sua string).

Depois de publicar, abra o site no tablet, use **Adicionar à tela inicial** e ele vira um app.

---

## 8) Problemas comuns

| Erro | O que fazer |
|---|---|
| `Connection string não configurada` | Refaça o passo 3 (rode `dotnet user-secrets list` na pasta do projeto). |
| `password authentication failed` | Copie a string de novo no Connect. Se continuar, redefina a senha do role no console do Neon. |
| Erro de SSL / certificado | Use o formato Npgsql e acrescente `;Trust Server Certificate=true` no final. |
| `relation "..." does not exist` | As tabelas não foram criadas: rode `dotnet ef database update`. |
| Primeiro acesso demora | O banco gratuito do Neon "dorme" quando fica parado e leva alguns segundos para acordar. O sistema tenta de novo sozinho. |
| `dotnet ef` não acha o projeto | Rode dentro da pasta onde está o `PainelBotecos.csproj`. |

**Segurança:** nunca coloque a string do Neon no Git. Se ela vazar, redefina a senha no console do Neon e atualize o user-secrets / a variável de ambiente.

---

Fonte: [Neon – setup com .NET](https://neon.com/guides/dotnet-neon-setup) (formato da string, botão Connect, conexão direta para migrations).


---

## Atualização: nova versão (visual novo, relatórios PDF/Excel)

1. Substitua os arquivos do projeto pelos novos e rode `dotnet restore` (entraram os pacotes **QuestPDF** e **ClosedXML**).
2. **Não precisa de migration nova**: o banco não mudou. Se você já criou a pasta `Migrations`, mantenha.
3. **Apagar os dados de exemplo** que a versão anterior cadastrou. No **SQL Editor** da Neon rode (mantém bares e usuários). **Só faça isso se ainda não lançou dados reais**, porque apaga produtos, lançamentos e listas:
   ```sql
   delete from "ItensLista";
   delete from "ListasCompra";
   delete from "Movimentos";
   delete from "Produtos";
   delete from "Categorias";
   ```
   (O mesmo SQL está em `limpar-dados-exemplo.sql`. Se algum nome de tabela der erro, veja os nomes em *Tables* no painel da Neon.)
4. Cadastre os produtos em **Cadastros**. A categoria pode ser criada na própria tela do produto.
5. **Relatórios**: menu *Relatórios* (ou botão *Exportar* em Compras) gera a lista em PDF ou Excel.
6. No Docker/hospedagem, o PDF precisa de `libfontconfig1` (já está no `Dockerfile`). A licença do QuestPDF está configurada como *Community* (gratuita para uso pessoal/pequeno).


### Atualização 2: só um tipo de acesso, logos e cores

- Não existe mais "Operador": todo usuário tem acesso completo. Quem já foi criado continua funcionando (inclusive o `operador@painel.local`); para mudar o nome que aparece, use *Minha conta* no canto inferior esquerdo.
- As variáveis `Seed__Operador*` foram trocadas por `Seed__Admin2Email` e `Seed__Admin2Senha` (opcionais).
- As cores dos dois bares são atualizadas sozinhas na próxima execução. Não precisa de migration.


### Atualização 3: compras, categorias e menu

- A aba **Relatórios** foi removida: o PDF e o Excel agora saem do botão **Exportar** na tela de Compras.
- Saíram o botão *Sugerir pelo estoque* e o envio por WhatsApp.
- Categorias agora podem ser **editadas e excluídas** (só se não tiverem produtos em nenhum dos bares).
- O sistema passou a se chamar **Controle de Estoque** e tem ícone novo. Não precisa de migration.

### Atualização 4: e-mail e senha, PDF novo

- **Trocar e-mail e senha do admin (pelas chaves da hospedagem, Render/Vercel):** mude `Seed__AdminEmail` e `Seed__AdminSenha` e faça um novo deploy.
  - **E-mail novo:** o sistema renomeia o usuário antigo para o e-mail novo (se não existir outro usuário fora das chaves), sem duplicar.
  - **Senha nova:** só é aplicada se `Seed__RedefinirSenha` = `true`. Coloque `true`, faça o deploy, entre para conferir e volte para `false` (senão a senha trocada em *Alterar senha* seria sobrescrita a cada início).
  - Para o segundo acesso use `Seed__Admin2Email` / `Seed__Admin2Senha`.
  - Dentro do sistema continua existindo *Conta → Alterar senha* para quem quiser trocar a própria senha.
- O **PDF da lista de compras** foi refeito: logo e cor do bar, data, dia da semana, hora de emissão, resumo (itens, categorias, para comprar, comprados), categorias em blocos, caixinha para marcar e espaço para anotações.
- Sair da conta agora pede confirmação. O menu lateral mostra uma explicação curta de cada aba.

### Atualização 5

- PDF novo: cabeçalho colorido com logo, sem os quadros de "para comprar/comprado"; caixinha de marcar redesenhada.
- Estoque nunca mostra número negativo: quando saiu mais do que o sistema tinha, aparece **0** com a etiqueta **Contar** (toque para contar e acertar).
- Card "Nova categoria" começa só com o **+** e abre o campo ao clicar.
