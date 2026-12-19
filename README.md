# RSS Feed Reader — estudo de Spec-Driven Development

MVP de um leitor de feeds RSS, criado para estudar **spec-driven development (SDD)** com **GitHub Spec Kit** e **GitHub Copilot** no Visual Studio Code.

O objetivo deste repositório é **aprender o método**: partir de requisitos de um cliente fictício e passar por constituição, especificação, plano e tarefas até chegar a um app funcionando.

![Lista de assinaturas](docs/assinaturas.png) 

## Origem

Segui o laboratório [Develop a greenfield application using GitHub Spec Kit](https://microsoftlearning.github.io/mslearn-github-copilot-dev/Instructions/Labs/LAB_AK_13_get-started-spec-driven-development.html), da Microsoft Learn. Os documentos do cliente fictício vêm do material do lab.

## Meu papel

O código e os documentos foram gerados pelo GitHub Copilot. Eu conduzi o fluxo, **li e avaliei o que a IA produziu em cada etapa** e testei o app no navegador, para entender como o método funciona.

## O que o app faz

- Adiciona uma assinatura a partir da URL de um feed.
- Lista as assinaturas, na ordem em que foram adicionadas.
- Mostra uma mensagem quando não há assinaturas.
- Recusa entrada vazia e URL duplicada.
- Mantém as assinaturas salvas depois de reiniciar o app.

Fora do escopo: o app só guarda a URL, **não busca nem mostra o conteúdo** dos feeds.

## O método

| Etapa | Comando | Documento |
|---|---|---|
| Constituição (regras do projeto) | `/speckit.constitution` | `.specify/memory/constitution.md` |
| Especificação (o quê) | `/speckit.specify` | `specs/001-subscription-list/spec.md` |
| Plano técnico (como) | `/speckit.plan` | `specs/001-subscription-list/plan.md` |
| Lista de tarefas | `/speckit.tasks` | `specs/001-subscription-list/tasks.md` |
| Implementação | `/speckit.implement` | pastas `backend/` e `frontend/` |

## Tecnologias

- Back-end: API em .NET com Entity Framework Core e **SQLite**
- Front-end: Blazor WebAssembly
- Contrato da API: OpenAPI

## Ambiente

Feito e testado no **macOS**. O lab original é escrito para Windows, então adaptei os comandos (`--script sh` no lugar de `--script ps`) e usei **SQLite** no lugar do SQL Server LocalDB, que só existe no Windows. **Não testei no Windows.**

## Como rodar

Requisitos: .NET SDK instalado.

Em um terminal, inicie o back-end:

```bash
dotnet run --project backend/RSSFeedReader.Api
```

Em outro terminal, inicie o front-end:

```bash
dotnet run --project frontend/RSSFeedReader.UI
```

Abra <http://localhost:5213> no navegador.

<!-- Para mostrar capturas de tela: salve as imagens em docs/screenshots/ e apague as marcas de comentário desta seção.

## Capturas de tela

![Lista de assinaturas](docs/screenshots/assinaturas.png)

-->

## O que aprendi

- Cada documento alimenta o seguinte: um erro na especificação passa para o plano, as tarefas e o código.
- A especificação define **o quê**, sem tecnologia. O plano define **como**.
- Dá para conferir o trabalho da IA comparando cada requisito da spec com as tarefas geradas.
- A IA fez escolhas por conta própria, como guardar só a URL do feed e usar SQLite. Elas aparecem nos documentos e precisam ser lidas.

## Créditos

Laboratório e documentos do cliente fictício: [MicrosoftLearning/mslearn-github-copilot-dev](https://github.com/MicrosoftLearning/mslearn-github-copilot-dev). Ferramentas: [GitHub Spec Kit](https://github.com/github/spec-kit) e GitHub Copilot.
