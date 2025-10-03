# Affari Tuoi Simulator

A high-performance Monte Carlo simulator for analyzing the "switch or stay" decision in the Italian game show "Affari Tuoi" (Deal or No Deal).

## What I'm Trying to Prove

This simulator is an **empirical experiment** to answer the question: 

> *"In a game scenario where I know that a high percentage of remaining packs are winning (red) packs, does switching my pack when offered give me an advantage?"*

At first glance, this seems similar to the Monty Hall problem where switching is always advantageous. However, there's a critical difference:

- **Monty Hall**: The host strategically reveals losing doors while avoiding the prize
- **This scenario**: Packs are opened/eliminated **randomly** throughout the game

**My hypothesis**: Even though I know more red (winning) packs remain at the end, switching provides **NO advantage** because the random eliminations provide no useful information. The knowledge that "more reds remain" is irrelevant when both my original pack and the switch option are drawn from the same randomly-filtered pool.

This simulator runs billions of games to **empirically prove** that this is NOT a Monty Hall scenario and that switching is statistically neutral (~0% advantage).

## The Simulation

The simulator models a simplified version of the game:

1. **Initial Setup**: 20 packs are available (10 Blue, 10 Red)
   - Red packs = "Winning" packs (higher value)
   - Blue packs = "Losing" packs (lower value)

2. **Game Flow**:
   - Player initially selects one pack (not opened)
   - Other packs are gradually eliminated/opened
   - When a specific number of packs remain, the player is offered a **switch** to another pack
   - The simulation tracks the outcome: did switching lead to a win or loss?

3. **Performance**: 
   - Multi-threaded parallel processing using all CPU cores
   - Can simulate billions of games in minutes
   - Real-time progress reporting

## Assumptions

- **Pack Distribution**: Exactly 10 blue packs (1-10) and 10 red packs (11-20)
- **Red = Win**: Red packs are considered "winning" outcomes
- **Switch Offer**: The switch is offered when a configurable number of packs remain
- **Filtering**: Only games where the remaining red pack percentage meets a threshold are counted
- **Random Selection**: All pack selections are uniformly random
- **No Strategy**: The initial selection and pack eliminations are random (no player strategy)

## How to Use

### Basic Usage

Run with default settings (1 billion games, 75% red threshold, switch offered at 6 packs remaining):

```bash
dotnet run
```

### Command Line Arguments

You can override defaults with up to 3 arguments:

```bash
dotnet run [RED_PERCENTAGE] [SWITCH_TIMING] [NUM_GAMES]
```

**Parameters:**

1. **RED_PERCENTAGE** (optional, default: 75)
   - Minimum percentage of red packs required for the game to count
   - Range: 0-100
   - Example: `80` means only count games where ≥80% of remaining packs are red

2. **SWITCH_TIMING** (optional, default: 6)
   - Number of packs remaining when switch is offered
   - Range: 0-20
   - Example: `5` means offer switch when 5 packs remain

3. **NUM_GAMES** (optional, default: 1,000,000,000)
   - Total number of games to simulate
   - Must be positive
   - Example: `100000000` for 100 million games

### Usage Examples

```bash
# Run with 80% red threshold
dotnet run 80

# Run with 80% red, switch at 5 packs remaining
dotnet run 80 5

# Run with 80% red, switch at 5 packs, simulate 100 million games
dotnet run 80 5 100000000

# Run with defaults for red% and timing, but only 10 million games
dotnet run 75 6 10000000
```

## Understanding the Results

### Sample Output

```
Starting simulation of 1,000,000 games...

Progress: 99.44% (994,426/1,000,000) - 63,112 games/sec

=== Results (Red% >= 75%, Switch proposed with 6 packs remaining) ===
Time elapsed:    16.62s
Games/second:    60,165

Effective games: 1,000,000
Same result:          729,560 (72.956%)
Switch → Win:         135,518 (13.552%)
Switch → Lose:        134,922 (13.492%)

Switch advantage: 0.060%
```

### Reading the Results

**Header Information:**
- `Red% >= 75%`: Only games where ≥75% of remaining packs were red are counted
- `Switch proposed with 6 packs remaining`: Switch was offered when 6 packs remained

**Performance Metrics:**
- `Time elapsed`: Total simulation time
- `Games/second`: Processing speed (higher = faster CPU/threading)

**Game Statistics:**
- `Effective games`: Number of games that met the red% threshold and were counted
  - Note: This may be less than total games if many were discarded

**Outcome Breakdown:**
- `Same result`: Switching resulted in the same color pack (didn't matter)
- `Switch → Win`: Switching changed a blue pack to a red pack (**switching won**)
- `Switch → Lose`: Switching changed a red pack to a blue pack (**switching lost**)

**Key Metric:**
- `Switch advantage`: The percentage point advantage of switching
  - **Positive value**: Switching is advantageous
  - **Negative value**: Switching is disadvantageous
  - **~0%**: Switching makes no difference

## Expected Results - Confirming the Hypothesis

The simulation confirms the hypothesis: **switching provides NO meaningful advantage** (~0%).

### Why the Results Prove This ISN'T Monty Hall

When filtering for scenarios with high red percentages (e.g., ≥75% red with 6 packs remaining):
- You're selecting games where ~6 out of 7 total packs are red
- Both your original pack AND the switch pack are drawn from this same biased pool
- **Typical results**: ~73% same color, ~13.5% switch to win, ~13.5% switch to lose
- **Switch advantage**: Close to **0%**

### The Critical Insight

Knowing that "more red packs remain" feels like useful information, but it's **irrelevant** because:
1. The eliminations were **random** (not strategic like Monty Hall's host)
2. Your original pack was selected from the same random process
3. The switch pack is selected from the same remaining pool
4. No information is revealed that wasn't already implied by random probability

In Monty Hall, the host's strategic avoidance of the prize creates asymmetry. Here, **random eliminations create symmetry** - both packs have equal probability of being red given the filtered scenario.

### The Verdict

This empirical simulation proves that even in favorable game conditions (high percentage of winning packs remaining), **switching is statistically neutral**. The superficial similarity to Monty Hall is misleading because random elimination ≠ strategic revelation.

## Building and Running

### Requirements
- .NET 10.0 SDK (or compatible version)

### Build
```bash
dotnet build
```

### Run
```bash
dotnet run
```