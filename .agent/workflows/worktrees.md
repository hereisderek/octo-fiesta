# Worktrees

```bash
git worktree add ../octo-fiesta.<branch> -b <branch> dev
# ... work, push, PR ...
git worktree remove ../octo-fiesta.<branch>   # refuses if dirty; commit or stash first
git worktree prune
git branch -d <branch>                         # only once merged
```

Check `git worktree list` at session start and end; leave none behind for merged branches.
