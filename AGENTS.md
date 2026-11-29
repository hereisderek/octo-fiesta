# AGENTS.md

Guide for AI coding agents. Deeper notes live in [`.agent/`](.agent/README.md).

## What this is

`octo-fiesta` is an ASP.NET Core (.NET 9) Subsonic proxy in front of Navidrome that searches and downloads from external providers (Deezer, Qobuz, Tidal, Yandex, SquidWTF, plus fork-only GDStudio and Apple Music).

This repo is a **fork** (`origin` = hereisderek/octo-fiesta) of upstream **V1ck3s/octo-fiesta**. Remotes: `origin` (fork), `upstream` (V1ck3s), `filipton` (intermediate fork, source of some PRs).

## Branches

- `dev` is the working and default branch. Upstream `dev` is merged into it regularly (daily `sync-upstream.yml`, or by hand).
- `pr/*` and `feat/*` are topic branches, some cut from upstream for PRs back to it. Do not rebase `dev`.

## Commands

```bash
dotnet restore && dotnet build --configuration Release
dotnet test --configuration Release        # CI runs exactly this
git diff --stat upstream/dev...dev         # the fork delta
```

## Rules for working in the fork

1. **Keep upstream merges cheap.** Put fork logic in new files, preferably `*.Fork.cs` partials, `ForkFeatures.cs`, or fork-only folders, and keep edits to upstream files to the smallest seam (ideally one line). See [.agent/fork-delta.md](.agent/fork-delta.md) for what already differs.
2. When changing an upstream-owned file, check whether upstream touched it recently (`git log upstream/dev -- <file>`).
3. Every provider is a pair: `IMusicMetadataService` + `IDownloadService` under `octo-fiesta/Services/<Provider>/`, wired in `Program.cs`. Multi-provider mode goes through `Services/Composite/`.
4. Add a test in `octo-fiesta.Tests/` for new logic. Fork-specific tests are named `*Fork*Tests` where practical.
5. New settings need an entry in `.env.example` and `docs/configuration.md`; new providers also `docs/supported-music-providers.md` and the README table.
6. Never commit credentials, `.env`, or `octo-fiesta/downloads/`.

## Worktrees

Use short-lived worktrees outside the repo (`../octo-fiesta.<branch>`). Remove them when the branch is merged: `git worktree remove <path> && git worktree prune`.
