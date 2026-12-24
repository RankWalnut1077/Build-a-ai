# Build a Ai — Balancing

## Milestone 1 baseline

The first prototype intentionally has no economy or production loop yet. These are starting targets for later implementation, not final values.

| System | Initial target | Design reason |
|---|---:|---|
| Starting build area | 50 × 50 m | Gives room for a first base without overwhelming new players |
| First world | Approx. 600 × 600 m | Compact exploration with varied terrain |
| Day cycle | 20 minutes | 10 min day, 5 min evening, 5 min night |
| Co-op | 1–4 players | Small groups are easier to host and synchronize |
| First tutorial | 10–15 minutes | Optional and easy to skip |
| Water cooling | 1 L/min per active server | Clear scaling pressure; to be tested |
| Closed-loop water loss | 10% per hour | Rewards infrastructure without constant micromanagement |

## Balancing principles

- Never make basic exploration dependent on hunger or thirst timers.
- Give players a useful first upgrade quickly, then gradually introduce automation.
- Keep resource costs readable and show the expected running costs before placement.
- Prefer deterministic simulation ticks and events over expensive per-object polling.
- Validate all rates with playtests before treating them as final.
