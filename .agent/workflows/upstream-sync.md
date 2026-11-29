# Sync with upstream

```bash
git fetch upstream
git log --oneline dev..upstream/dev        # what is incoming
git merge upstream/dev                     # merge, never rebase dev
dotnet build -c Release && dotnet test -c Release
```

- The `sync-upstream.yml` workflow does this daily and opens a `sync/upstream-dev-<sha>` PR when needed.
- On conflicts, keep the upstream structure and re-apply the fork seam on top (see the hotspot list in [../fork-delta.md](../fork-delta.md)).
- If a merge breaks fork tests, fix in a separate `fix:` commit (past examples: "fix: broken tests after upstream merge").
- Update `fork-delta.md` if the fork surface changed.
