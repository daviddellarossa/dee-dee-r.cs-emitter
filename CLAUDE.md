# dee-dee-r.cs-emitter — Claude Instructions

## Code style

- **Always brace `if`/`for`/`foreach`/`while`/`do` bodies**, even single-statement ones.
- **Never align `=` (assignment or comparison) with extra spaces** to make columns line up. Single space around operators, no vertical alignment.
- **No magic numbers or strings** — use named `const`/`static readonly` fields instead of inline literals.
- **XMLDoc on every class and every public/protected/internal member**, plus private members when the *why* isn't obvious from the name alone.
- Write no comments by default. Add one only when the *why* is non-obvious (a hidden constraint, a workaround for a specific bug, a subtle invariant) — never explain *what* the code does, since well-named identifiers already do that.
- Prefer editing existing files over creating new ones. No error handling for paths that can't happen — trust internal invariants; validate only at real boundaries. No feature flags or backwards-compatibility shims when the code can just change. No half-finished implementations.

## Workflow

For any piece of implementation work: **plan → explicit approval → branch → implement → stop for review → commit → PR → request a Copilot review → address feedback only on explicit go-ahead → push → the user merges.** Don't skip or compress steps, and don't act ahead of an explicit go-ahead at each gated step.

- When replying to a Copilot review comment: one sentence — what changed and the commit it landed in, or the reason if declined. Longer reasoning belongs in the commit message and the PR body, not a reply nobody asked to read twice.
- Once a PR has had its first full review, re-requesting Copilot is an *incremental* re-review ("review the new pushes"), not a fresh full one.
- Reply to every addressed comment, then resolve its thread — never resolve without a reply, never reply without eventually resolving.

## Commits and PRs

- **Never** add a `Co-Authored-By:` trailer or any AI-attribution line to a commit message or a PR body.
- Write commit messages in the imperative mood, focused on *why*, not *what*.
- Stage specific files by name — never `git add -A` or `git add .`.
- Create new commits; never amend a commit that has already been pushed or reviewed.

## Response style

- Terse: a one-sentence update at key moments while working, a couple of sentences at the end — no restating what was just done.
- No unsolicited emoji.
- Reference code as `file_path:line_number` so the location is navigable.
