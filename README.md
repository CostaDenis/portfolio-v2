# portfolio-v2

Este projeto é a evolução do meu portfólio pessoal, agora desenvolvido com Blazor WebAssembly (WASM) e Tailwind CSS.
Ele recria a interface do Visual Studio Code, porém com um foco muito maior em arquitetura, componentização e organização do código.

**Acesse:** https://costadenis.github.io/portfolio-v2/

![Preview](Docs/portfolio.jpg)


## Tecnologias utilizadas

[![Deploy](https://github.com/CostaDenis/portfolio-v2/actions/workflows/main.yml/badge.svg)](https://github.com/CostaDenis/portfolio-v2/actions/workflows/main.yml)
![.NET 9](https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&logoColor=white)
![Blazor WebAssembly](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)
![Tailwind CSS 4](https://img.shields.io/badge/Tailwind%20CSS-4-06B6D4?logo=tailwindcss&logoColor=white)
![GitHub Pages](https://img.shields.io/badge/GitHub%20Pages-deploy-222222?logo=githubpages&logoColor=white)
![Licença MIT](https://img.shields.io/badge/licen%C3%A7a-MIT-green)

## Contexto

O Portfolio v2 é uma evolução direta do meu <a href="https://github.com/CostaDenis/Portfolio">portfólio anterior</a>, que foi desenvolvido utilizando HTML, Tailwind CSS e JavaScript puro.

Embora o projeto anterior cumprisse seu papel, ele acabou se tornando pouco escalável e difícil de manter, especialmente à medida que novas seções e projetos eram adicionados.

Neste novo projeto, a proposta foi reconstruir tudo do zero, aplicando conceitos que já utilizo no backend com .NET.

## Motivação

A principal motivação deste projeto foi explorar a componentização dentro do ecossistema .NET, utilizando o Blazor como base.
Essa abordagem torna a aplicação mais arquitetural, mais organizada e mais fácil de compreender e evoluir ao longo do tempo.

Como exemplo prático:
no portfólio antigo, cada novo projeto exigia copiar e colar toda a estrutura HTML (junto com as classes de Tailwind) de um card existente, o que fazia as páginas crescerem rapidamente e se tornarem difíceis de manter.

No Portfolio v2, basta instanciar um componente e passar um DTO (ProjectDTO), que contém todas as informações necessárias para renderizar o card.
Isso reduz duplicação de código, melhora a legibilidade e facilita futuras manutenções e expansões.

Criando novo card de projeto (antigo):

![Código antigo](Docs/antigo.png)

Criando novo card de projeto (novo):

![Código novo](Docs/novo.png)

## Funcionalidades

- **Interface no estilo VS Code:** barra de título com menus funcionais (File, Edit, View e Help), barra lateral de navegação e barra de status.
- **Quatro temas:** Visual Studio Dark, One Dark, Monokai Light e Winter is Coming. A escolha fica salva no navegador.
- **Tela de carregamento:** imita a janela do VS Code, mostra o progresso real do download do Blazor e já aparece no tema escolhido pelo visitante.
- **Página 404 personalizada:** um "arquivo" `PageNotFound.cs` que lança uma exceção com a rota digitada e sugere as páginas existentes.
- **Conteúdo orientado a dados:** projetos, entregas, contatos e itens de menu vêm de arquivos JSON.

## Descrição das seções

### Início

Uma apresentação sobre quem sou, minha trajetória, a pós-graduação em Arquitetura de Software Distribuído e o projeto que melhor representa meu trabalho atualmente.

### Projetos

Projetos desenvolvidos para aplicar conceitos de backend, arquitetura, APIs e boas práticas, com código aberto, demonstrações quando disponíveis e tecnologias utilizadas na prática.

### Entregas

O que já entreguei profissionalmente, exibido como um `git log` no terminal do VS Code. Cada entrega é um commit que pode ser expandido para mostrar as tecnologias e o que foi feito.

### Contatos

Meus contatos, exibidos como um objeto JSON. Aberto a oportunidades como desenvolvedor .NET e projetos freelance.

### Configurações

Troca entre os temas disponíveis.

## Estrutura do projeto

O código é organizado por funcionalidade: o que muda junto fica junto. Cada página mora na pasta da sua feature, junto com os componentes e DTOs que usa (a rota vem da diretiva `@page`, não da pasta).

```
├── Features/
│   ├── Home/            # página inicial, foto e apresentação
│   ├── Projects/        # página, cards, mapa de tecnologias e DTOs
│   ├── Deliveries/      # página no formato git log, prompt e DTOs
│   ├── Contacts/        # página e linhas no formato JSON
│   └── Settings/        # página e cards de tema
├── Shared/
│   ├── Layout/          # layout, menus, barra de status e MenuService
│   ├── Theming/         # temas e ThemeService
│   └── PageNotFound.razor
└── wwwroot/
    ├── data/            # JSONs de projetos, entregas, contatos e menus
    ├── css/             # input.css (Tailwind) e output.css (gerado)
    ├── js/              # aplicação e persistência do tema
    └── imgs/
```

## Dados dinâmicos

As informações de projetos, entregas, contatos e menus ficam em arquivos `.json` dentro de `wwwroot/data`.
No Blazor, esses arquivos são consumidos via `HttpClient`, convertidos para DTOs e então utilizados pelos componentes responsáveis pela renderização:

```csharp
MainProjects = await _Http.GetFromJsonAsync<List<ProjectDTO>>("data/MainProjects.json");
```

Para adicionar um projeto, basta incluir uma entrada no JSON e a imagem (em WebP) em `wwwroot/imgs/projects`:

```json
{
    "name": "Portfolio Hub",
    "path": "imgs/projects/portfolio-hub.webp",
    "techs": ["DotNet", "CSharp", "Blazor", "TailwindCSS", "SQL", "Docker"],
    "description": "Gerenciador de carteiras de investimento...",
    "url": "https://github.com/CostaDenis/portfolio-hub"
}
```

Os valores de `techs` são os nomes do enum `ETech`, e o `TechMap` converte cada um no ícone exibido no card.
O campo `deployUrl` é opcional: quando presente, o card exibe também o botão de Deploy.

As entregas ficam em `Deliveries.json`, da mais recente para a mais antiga:

```json
{
    "date": "2026-04",
    "title": "Sistema de gestão contábil",
    "type": "feat",
    "context": "Freelance para a AMCF Contabilidade",
    "techs": [".NET 10", "ASP.NET Core", "Blazor WebAssembly", "EF Core", "PostgreSQL"],
    "sections": [
        { "title": "Adicionado", "items": ["Livro Diário, Razão, Balancete, DRE e Balanço Patrimonial..."] }
    ]
}
```

## Deploy

O projeto é publicado automaticamente no GitHub Pages via GitHub Actions a cada push na branch `main`.

## Pré Requisitos para executar localmente

- <a href="https://dotnet.microsoft.com/pt-br/download/dotnet/9.0">.NET 9</a>

- <a href="https://nodejs.org/pt/download">Node.js</a>

## Executando

Clone o repositório:
  ```bash
  git clone git@github.com:CostaDenis/portfolio-v2.git
  ```

Instale as dependências do NPM na pasta do projeto:
  ```bash
  npm install
  ```

Inicie o Tailwind CSS:
  ```bash
  npm run watch
  ```

Execute a aplicação:
  ```bash
  dotnet watch run
  ```
