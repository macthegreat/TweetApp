# Agent guidance for TwitterApp

## Project type
- .NET 10 console application.
- Single project in `TwitterApp.csproj` targeting `net10.0`.
- Uses top-level statements in `Program.cs`.

## Build and run
- Use `dotnet run` from the repository root.
- `dotnet build` is the standard compile check.

## What to know about the codebase
- `Program.cs` is the only application source file.
- The current code is an early-stage interactive console program.
- There are no tests or additional documentation files in the workspace.

## Recommended behavior for AI agents
- Prioritize minimal, safe changes unless the user explicitly requests a feature extension.
- Preserve the simple console app structure and avoid introducing unrelated frameworks.
- If implementing logic, keep the solution easy to understand and test manually with `dotnet run`.

## Notes
- No existing `AGENTS.md`, `.github/copilot-instructions.md`, or docs were found.
- If the project grows, add a `README.md` or `CONTRIBUTING.md` for build/test workflows and coding conventions.
