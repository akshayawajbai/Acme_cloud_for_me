# Graphify: the local code graph

Graphify reads the source with tree-sitter and writes a graph of files, classes, methods, components, SQL objects and how they refer to each other (`graphify-out/graph.json`). Claude Code and developers query it to find code without grepping through thousands of files. It is a **navigation aid**: the source code is always the truth, and the rules and decisions live in `.claude/architecture`, not in the graph.

The graph is built on your own computer, offline, with no API key and no model call (`--code-only`). It is never committed (`graphify-out/` is in `.gitignore`).

While most services are empty skeletons (only Auth and Administration have features so far) the graph adds little: grep is enough. It pays off as the services get features.

## Set up and refresh

```powershell
.\scripts\setup-graphify.ps1             # installs the pinned Graphify with uv, builds the graph if there is none, writes the two views
.\scripts\setup-graphify.ps1 -Status     # tool version, graph age, commits and files it is behind
.\scripts\setup-graphify.ps1 -Refresh    # rebuild when the graph is behind the current commit
.\scripts\setup-graphify.ps1 -Rebuild    # rebuild from scratch
.\scripts\setup-graphify.ps1 -NoViews    # any of the above without the two browser views
```

- Every run (except `-Status`) also writes two browser views next to the graph, when they are missing or older than `graph.json`: `graphify-out/graph.html` (interactive node graph, every node) and `graphify-out/GRAPH_TREE.html` (collapsible folder > file > symbol tree with an inspector). Open them in any browser, no server needed. They are ignored by Git like the rest of `graphify-out/`.

- Needs `git` and `uv` (`winget install --id astral-sh.uv -e`; `uv` fetches Python 3.12 itself). The script never commits, never pushes and writes only to `graphify-out/` and the `uv` tool environment.
- Every build starts from an empty `graphify-out/`, because `update` and `extract` re-read every file anyway and a reused graph keeps the nodes of deleted code.
- Run `-Status` after `git pull` or a branch switch. Rebuild when it says the graph is behind.

## What is indexed (`.graphifyignore`)

Indexed: `Source/Backend/src` (C#), `Source/Frontend/*/src` (TypeScript, TSX; the shared `src/app` and `src/designSystem` once, from the reference app `admin`). There is no SQL to index: the databases are the existing system's and no script lives in the repository (`Source/Database/README.md`).

Not indexed, on purpose: backend tests and `Source/Tests/` (they flood every answer), Markdown and `Doc/`, `.claude/`, configuration that holds passwords or keys (`appsettings*.json`, `.env*`, `launchSettings.json`, `.pubxml`), `.github/`, `deployment/`, `scripts/`, build output.

## Querying (each call takes a few seconds)

| Question | Command |
|---|---|
| Who uses a class | `graphify affected "usercontextdata" --depth 1 \| head -40` (use the **lowercase** class name) |
| Who calls a method | `graphify affected "ConversionHelper.ToSafeRichText()"` |
| Where does a feature live | `graphify query "<identifier words>" --budget 1500` (matches words of identifiers, not sentences) |
| One symbol and its links | `graphify explain "Source/Backend/src/Shared/AcMECloud.Unified/Models/UserContextData.cs::UserContextData"` |
| Route between two symbols | `graphify path "<A>" "<B>"` |

Exit code 3 means the name is ambiguous. Why: a C# type used in other files is also stored as a name-only node (for example `usercontextdata`) that holds every `references` edge, next to the real node in its file. The real node holds the members and `calls`. Use the lowercase name for "who uses it", the `path::Symbol` form for the definition.

`affected` has no budget option and can print thousands of lines: always pipe it to `head` or filter it (`| grep Services/Finance/`).

## Measured

Not measured on this repository yet. In the reference project (Graphify 0.9.111, about 3,600 code files) a full build took about 150 s and 60 MB, a query about 6 s, and two builds of the same commit were not byte-identical (do not compare graphs by hash). Record the numbers here after the first build of a repository with features: files indexed, nodes and edges, size, build time, query time, a secret scan of the graph, and an `affected` probe checked against grep.

## Limits (know these before trusting an answer)

- **No runtime wiring.** `Program.cs` and `GlobalUsings.cs` produce no symbols: DI registration, middleware order, YARP routes and filters are not in the graph.
- **No SQL.** The existing procedures, tables and views live only in the existing databases, so the graph has no SQL nodes. A C# repository links to the `StoredProcedure.cs` / `QueryText.cs` constant; which existing object it names is recorded in `.claude/architecture/{S}/database.md`.
- **Frontend copies.** The shared code is indexed from `admin` only.
- **It can be behind.** Check with `-Status`.
- Tests are not in the graph: tests mirror the source folders, so find them by path.

## Updating the pinned version

`scripts/setup-graphify.ps1` holds the pinned version (`$PinnedVersion`). To change it: install the new version in a scratch folder, run the build and the checks above (size, time, the `affected` probes against grep, the secret scan), then change the pin in a reviewed change. The package on PyPI is **`graphifyy`** (two y); do not install look-alike names.

## Not used, on purpose

Graphify's hosted service and MCP server, the semantic (LLM) extraction of documents, the `graphify hook install` git hooks, and the always-on Claude Code hook (`graphify claude install`). The graph is built locally by each developer, with no CI or shared graph (decision taken over from the reference project).
