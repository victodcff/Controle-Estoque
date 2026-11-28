# Controle de Estoque

Painel de **estoque e lista de compras** para os bares **Tô chegando** e **Oh di casa**.
ASP.NET Core MVC (.NET 10) + Identity + EF Core + PostgreSQL (Neon).

Para colocar o banco no ar, siga o **PASSO-A-PASSO-NEON.md**.

## O que tem

- **Modo claro e escuro** (segue o aparelho; botão no topo).

- **Seletor de bar** no topo: cada bar tem seus próprios produtos, lançamentos e listas.
- **Estoque** (tela principal, no estilo do app atual): abas por dia, categorias, botões grandes de **Abastecimento** e **Vendidos**, busca, salvamento automático e indicador de sincronização.
- **Contagem de estoque:** toque no número do estoque e informe quanto tem agora. O sistema grava o ajuste.
- **Alerta de mínimo:** produtos no mínimo ou zerados ficam destacados.
- **Lista de compras** por categoria: painel ao lado com os produtos (toque para incluir, toque de novo para somar), criar produto na hora, copiar a última lista, copiar como texto e **exportar em PDF ou Excel** (com opção de só o que falta comprar).
- **Resumo semanal** (entradas, vendidos, mais vendidos, itens em alerta) e **histórico** de lançamentos com o usuário que fez.
- **Cadastros**: cadastro, categorias, unidade (un/kg/cx/L/pct), mínimo e ideal.
- **Login com Identity:** todos os usuários têm acesso completo (perfil único). Senha com hash, bloqueio após 5 tentativas, troca de senha e **nome de exibição editável** em *Minha conta*.
- **Escolha do bar:** depois do login aparece uma tela com as logos dos dois bares; depois dá para trocar pelo seletor no menu lateral.
- **PWA:** dá para instalar no tablet pela opção "Adicionar à tela inicial".

## Como o estoque é calculado

`estoque = abastecimentos + ajustes de contagem − vendidos`

Na primeira vez, faça uma **contagem** de cada produto para informar o que já existe.

## Estrutura

```
Controllers/   Estoque, ListaCompras, Produtos, Resumo, Conta, Bar
Models/        um arquivo por modelo
ViewModels/    um arquivo por view model
Requests/      corpos das chamadas JSON
Relatorios/    PDF (QuestPDF) e Excel (ClosedXML) da lista de compras
Data/          AppDbContext e DbSeeder (bares e usuários (sem produtos de exemplo))
Services/      ConnectionStringHelper (aceita a URL do Neon), formatação, cálculo de estoque
Views/         telas Razor
wwwroot/       css, js, manifest, service worker, ícones
Dockerfile     para hospedar
```

## Rodar local

```
dotnet user-secrets set "ConnectionStrings:Default" "<string do Neon>"
dotnet ef migrations add Inicial
dotnet ef database update
dotnet run
```

Login de desenvolvimento: `admin@painel.local` / `Trocar@123` (somente em `appsettings.Development.json`).

## Decisões que você pode mudar

- **Semana:** as abas mostram segunda a domingo. Se o bar fecha na segunda, dá para esconder esse dia em `Views/Estoque/Index.cshtml`.
- **Categorias** são compartilhadas entre os dois bares; os **produtos** são separados.
- **Sugestão de compra:** para cada produto no mínimo ou abaixo, sugere `ideal − estoque` (se o ideal for 0, usa o dobro do mínimo).
- **Fuso:** datas usam UTC−3 fixo (Fortaleza/Brasília, sem horário de verão).

## Ideias para depois

Fornecedores e preços, custo por semana, exportar para planilha, usuário preso a um bar, aviso de produto parado.


## Logos dos bares

Ficam em `wwwroot/img/bares/` com o nome do bar em minúsculas e sem acento (`to-chegando.png`, `oh-di-casa.png`). O favicon da aba muda conforme o bar (`*-32.png`, `*-apple.png`). Para trocar uma logo, substitua o arquivo.

## Atualização 6
- PDF da lista de compras refeito no estilo limpo: faixa fina na cor do bar, logo ao lado do nome, data e hora de emissão à direita. Item marcado fica com a linha inteira riscada (nome, quantidade e unidade). Na lista da tela também.
- Estoque: ao lançar "Vendidos" acima do que existe, aparece um aviso com opções de abastecer e vender, vender mesmo assim ou cancelar. Nunca bloqueia a venda.

## Atualização 7
- Exportar PDF/Excel: por padrão só sai o que falta comprar; "Incluir itens já comprados" mostra tudo (riscado).
- Categorias: criar e editar abrem um cartão pequeno (nome + Criar/Cancelar). Excluir com produtos avisa e oferece "Ir para os produtos" ou "Excluir mesmo assim" (produtos vão para "Sem categoria").
- Formulário de produto centralizado.
- PWA completo: manifest com ícones normais e maskable, atalhos (Estoque, Compras), service worker com cache de estáticos e tela offline, botão "Instalar app" na conta (aparece quando o navegador permite). Exige HTTPS (Render/Vercel já têm).

## Atualização 8
- Excluir categoria "mesmo assim" agora apaga também os produtos dela (com lançamentos e itens de lista).
- Guia novo: PUBLICAR-NO-RENDER.md.
