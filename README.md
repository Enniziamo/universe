# BlackHole Universe

A deterministic, single-process universe simulation in C# / .NET 10.
It starts at the Big Bang and evolves through cooling, structure
formation, chemistry, abiogenesis and biological evolution — all in
real time in the console, with SQLite persistence.

```
Big Bang
  -> gravity / structure formation
  -> cooling (thermodynamics)
  -> atoms condense
  -> molecules synthesize
  -> organic compounds polymerize
  -> first cells appear
  -> ecology, predation, reproduction
  -> natural selection and biodiversity
```

## Run

```bash
cd "Projects/c#/universe"
dotnet run
```

Press `Ctrl+C` to stop. The full world state is saved on shutdown and
restored the next time you start, so the universe continues exactly
where it left off.

The `net10.0` SDK is required. The only NuGet dependency is
`Microsoft.Data.Sqlite`.

## Live web dashboard

The simulation starts a local, read-only dashboard alongside the
console loop:

```
http://127.0.0.1:5080
```

If that port is busy, the next free port in `5080-5089` is used; the
actual URL is printed on startup. The page polls `/api/state` once per
second and shows the current epoch, temperature, tick, entity counts,
live charts, environment gauges, black holes, dominant species and the
event log. `/api/health` returns a tiny health/status payload.

The dashboard binds to `127.0.0.1` only and has no external JavaScript
or CSS dependencies. Disable it or change the port in
`Core/SimulationConfig.cs`:

| Option | Default | Meaning |
| --- | --- | --- |
| `EnableWebDashboard` | true | start the localhost panel |
| `WebPort` | 5080 | first port to try |

## What you will see

Each status line reports the tick, universe age (million years),
temperature, epoch and entity counts:

```
Tick    575 | yas    401.5 Myr | T 2.5E+002 K | Life
  madde    7 | atom  704 | molekul  999 (organik  22) | kara delik  1 | hucre  600 | tur  72
  Shannon=2.60 genetik=0.234 tur=72 birey=600 | su 0.48 O2 1.00 kaynak 5000
```

Milestones (first atoms, first molecules, first organics, first black
hole, first life, mass extinction) are printed and written to the
`Events` table.

## Simulation pipeline

Every physics sub-step runs the systems in this order:

1. `SimulationClock` advances and `Thermodynamics`/`Spacetime` update
   temperature and scale factor.
2. `Gravity` integrates N-body motion, merges collisions and turns
   sufficiently massive remnants into black holes.
3. `ChemistryEngine` condenses matter into atoms, synthesizes
   molecules from temperature-dependent recipes and polymerizes
   organic compounds.
4. `Ecosystem` updates the environment, starts life when conditions
   allow, then runs metabolism, adaptation, predation, reproduction
   and natural selection.

## Epochs

| Temperature | Epoch | What happens |
| --- | --- | --- |
| > 1e9 K | Inflation | matter/space expanding |
| > 1e6 K | Nucleosynthesis | particles and light elements |
| > 5000 K | Recombination | atoms form, universe clears |
| > 500 K | First Stars | stars, black holes, molecules |
| > 350 K | Chemistry | organic chemistry accelerates |
| > 200 K | Life | first cells, ecosystems |
| ≤ 200 K | Evolution | selection, adaptation, biodiversity |

Thresholds live in `Universe/UniverseRules.cs`.

## Project layout

```
Core/       engine loop, world state, clock, deterministic RNG, config
Storage/    SQLite checkpoints and event log
Universe/   Big Bang, epoch rules, black holes
Physics/    Vec3, matter, gravity, energy, thermodynamics, spacetime
Chemistry/  atoms, molecules, reactions, chemistry engine
Biology/    DNA, cells, metabolism, mutation, reproduction
Ecology/    environment, ecosystem, food chain, biodiversity
Evolution/  genetics, populations, natural selection, adaptation
Web/        localhost dashboard, snapshot publisher and JSON API
```

## Persistence

`universe.db` contains:

- `Checkpoints` — one row with tick, universe age, PRNG state and the
  complete world as JSON in `WorldJson`.
- `Events` — human-readable event history with universe age.

Old databases are migrated automatically: the `WorldJson` column is
added if it does not exist. If the JSON cannot be read, the simulation
falls back to a fresh Big Bang while preserving the saved age/PRNG
state.

## Determinism

All randomness goes through `RandomManager` (xorshift64*). Its state is
part of the checkpoint, so the same seed and the same tick produce the
same universe. Change `SimulationConfig.Seed` for a different one.

## Configuration

Edit `Core/SimulationConfig.cs`:

| Option | Default | Meaning |
| --- | --- | --- |
| `Seed` | 2026 | deterministic universe seed |
| `TimeScale` | 20 | million years per real second |
| `MaxPhysicsStep` | 1.0 | max million years per sub-step |
| `CheckpointIntervalSeconds` | 30 | real seconds between autosaves |
| `InitialMatterCount` | 256 | Big Bang particles |
| `InitialUniverseRadius` | 40 | initial cloud radius |
| `MaxAtoms` | 12000 | atom budget |
| `CarryingCapacity` | 600 | max living cells |
| `EnableLife` | true | allow abiogenesis |
| `EnableWebDashboard` | true | start the localhost panel |
| `WebPort` | 5080 | first port to try (5080-5089) |

## Simplified physics

This is an emergent toy universe, not a research cosmology. Gravity,
expansion, temperatures and chemical rates are deliberately scaled to
make the whole arc observable in under a minute. The structure is
designed so any individual model can be replaced without touching the
engine.
