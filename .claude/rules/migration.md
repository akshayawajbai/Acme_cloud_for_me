---
paths:
  - "Doc/Migration/**/*.md"
---

# Migration records (loaded when a migration phase document is opened)

Load `.claude/skills/migration/SKILL.md` before working on a phase. The records every phase folder keeps (example: `Doc/Migration/Admin/02-Users-Roles-Rights`; format: `Doc/Migration/README.md`, "The phase records"):

- **`DECISIONS.md`:** every question asked of the owner during the phase, written down as soon as it is answered: the date, the question, the options offered, the answer in the owner's words (quoted), and what it changed. Unanswered questions under "Open". Earlier answers are never edited; a change of mind is a new entry.
- **`HISTORY.md`:** one entry per change, newest first (date, what changed, why, the checks and their results), including every fix and redesign after the phase was built; the same change as one line in `Doc/Migration/{Project}/HISTORY.md`.
- **`SUMMARY.md`:** written when the phase is built and checked (status, what it delivers, checks, decisions, open items, how to use it); kept current until the owner accepts the phase, then the acceptance date.
- `PHASE.md` is the owner's: only its status or the log section it provides is edited.
