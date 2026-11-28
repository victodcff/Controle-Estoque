<div align="center">

<img src="wwwroot/icon-192.png" width="96" alt="Controle de Estoque" />

# Controle de Estoque

**Estoque e lista de compras para bares e restaurantes.**<br/>
Rápido no celular, bonito no tablet, simples de usar no meio do movimento.

<br/>

![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core_MVC-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![Neon](https://img.shields.io/badge/Neon-00E599?style=for-the-badge&logo=neon&logoColor=black)
![Render](https://img.shields.io/badge/Render-46E3B7?style=for-the-badge&logo=render&logoColor=black)
![PWA](https://img.shields.io/badge/PWA-instalável-5A0FC8?style=for-the-badge&logo=pwa&logoColor=white)

</div>

---

## Sobre

O **Controle de Estoque** troca o caderninho e as planilhas por um painel único, pensado para quem toca um bar: lançar o que chegou, o que saiu, ver o que está acabando e montar a lista de compras em poucos toques.

Cada bar tem seus próprios produtos, lançamentos e listas, e dá para alternar entre eles com um toque. O visual muda de cor conforme o bar selecionado.

## Destaques

| | |
|---|---|
| **Estoque do dia** | Navegação por semana, produtos agrupados por categoria e botões grandes de **Abastecimento** e **Vendidos**. Tudo salva sozinho. |
| **Contagem rápida** | Toque no número do estoque, informe quanto tem de verdade e o sistema ajusta o saldo. |
| **Aviso de venda sem estoque** | Ao vender mais do que existe, aparece um aviso com a opção de lançar o abastecimento na hora. A venda nunca é bloqueada. |
| **Alertas de mínimo** | Produtos baixos, zerados ou com venda além do estoque ficam destacados, com filtro **Em alerta**. |
| **Lista de compras** | Painel de produtos por toque, quantidade com + e −, criação de produto na hora, cópia da última lista e checkbox de comprado. |
| **PDF e Excel** | A lista sai pronta para levar ao mercado, com a logo do bar. Por padrão só o que falta comprar. |
| **Resumo semanal** | Total abastecido, vendido, mais vendidos e itens em alerta, mais um histórico de quem lançou o quê. |
| **Cadastros** | Produtos, categorias, unidades (un, kg, cx, L, pct), estoque mínimo e ideal. |
| **Claro e escuro** | Duas paletas, com troca em um toque e memória da escolha. |
| **App instalável (PWA)** | Instala no celular ou tablet, abre em tela cheia e avisa quando está sem conexão. |

## Como o estoque é calculado

```
estoque = abastecimentos + ajustes de contagem − vendidos
```

Quando o saldo fica abaixo de zero, a tela mostra **0** com a etiqueta **Faltou N**. Uma contagem acerta o saldo e tira o alerta.

## Telas

| Tela | Para que serve |
|---|---|
| **Entrar** | Login com e-mail e senha, com olhinho para conferir o que foi digitado. |
| **Escolher bar** | Tela com as logos dos bares, exibida depois do login. |
| **Estoque** | Lançar abastecimento e vendidos, contar o estoque e ver os alertas. |
| **Compras** | Montar a lista do dia, marcar o que foi comprado e exportar. |
| **Resumo** | Visão da semana e histórico de lançamentos. |
| **Cadastros** | Produtos e categorias. |
| **Conta** | Nome de exibição e troca de senha. |

## Tecnologias

- **ASP.NET Core MVC** (.NET 10), com Razor, JavaScript puro e CSS próprio, sem framework de interface
- **ASP.NET Core Identity** para login, senha com hash e bloqueio após tentativas erradas
- **Entity Framework Core** com **PostgreSQL** (hospedado no **Neon**)
- **QuestPDF** para o PDF e **ClosedXML** para o Excel
- **Docker** e **Render** para a hospedagem
- **PWA** com manifest, service worker e tela offline

## Estrutura

```
Controllers/    Estoque, ListaCompras, Produtos, Categorias, Resumo, Conta, Bar, Relatorios
Models/         entidades do banco
ViewModels/     modelos das telas
Requests/       corpos das chamadas JSON
Relatorios/     geração do PDF e do Excel
Data/           contexto do banco e criação dos dados iniciais
Services/       cálculo de estoque, formatação, ícones, conexão
Views/          telas Razor
wwwroot/        css, js, ícones, manifest e service worker
```

## Rodando na sua máquina

Você precisa do **.NET 10 SDK** e de um banco PostgreSQL (o plano gratuito do [Neon](https://neon.tech) serve).

```bash
git clone https://github.com/victodcff/Controle-Estoque.git
cd Controle-Estoque

dotnet user-secrets set "ConnectionStrings:Default" "Host=...;Database=...;Username=...;Password=...;SSL Mode=Require"
dotnet user-secrets set "Seed:AdminEmail" "voce@exemplo.com"
dotnet user-secrets set "Seed:AdminSenha" "UmaSenhaForte123"

dotnet run
```

As tabelas são criadas na primeira execução. Detalhes em [PASSO-A-PASSO-NEON.md](PASSO-A-PASSO-NEON.md).

## Variáveis de ambiente

| Chave | Para que serve |
|---|---|
| `ASPNETCORE_ENVIRONMENT` | `Production` em produção |
| `DATABASE_URL` | String de conexão do PostgreSQL (aceita o formato `postgresql://`) |
| `Seed__AdminEmail` | E-mail do administrador |
| `Seed__AdminSenha` | Senha do administrador (mínimo 8 caracteres, com letras e números) |
| `Seed__Admin2Email` | Segundo acesso, opcional |
| `Seed__Admin2Senha` | Senha do segundo acesso, opcional |
| `Seed__RedefinirSenha` | `true` apenas para forçar a senha das chaves; depois volte para `false` |

Em produção não existe senha padrão: os acessos só são criados a partir dessas chaves.

## Publicação

O projeto tem `Dockerfile` pronto. O passo a passo para colocar no ar com **GitHub + Render + Neon** está em [PUBLICAR-NO-RENDER.md](PUBLICAR-NO-RENDER.md).

## Segurança

- Senhas com hash (Identity) e bloqueio temporário após 5 tentativas erradas
- Todas as telas exigem login
- Proteção contra falsificação de requisições (antiforgery) em todos os envios
- Chaves de sessão guardadas no banco, então o login sobrevive a novos deploys
- Nenhuma senha ou string de conexão no código: tudo vem de variáveis de ambiente

## Histórico de mudanças

As notas de cada versão estão em [NOTAS-DE-VERSAO.md](NOTAS-DE-VERSAO.md).

---

<div align="center">
<sub>Feito para o balcão: poucos toques, resposta rápida e nada que atrapalhe a noite.</sub>
</div>
