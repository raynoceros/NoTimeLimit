# NoTimeLimit: C# State Injection Framework for PEAK

A high-performance C# modification for the game **PEAK** that intercepts the session management lifecycle to neutralize time-limit constraints across all difficulty tiers.

## 🛠 Technical Overview

This project serves as a practical implementation of **Runtime IL (Intermediate Language) Hooking** and **State Injection**. Instead of simply modifying game assets, this mod programmatically overrides the engine's internal timer logic to ensure a consistent, unconstrained user experience without destabilizing the core game loop.

### Key Engineering Challenges

* **Lifecycle Interception:** Identifying the specific `SessionManager` or `TimerSystem` classes within the compiled binaries to safely hook the countdown logic.
* **Difficulty Scaling Logic:** Ensuring the modification scales across different difficulty presets, which often utilize distinct decrement multipliers or separate logic branches.
* **State Consistency:** Maintaining the integrity of the game's "Win/Loss" state triggers after the primary failure condition (time exhaustion) has been neutralized.

## 🚀 Implementation Details

* **Technology:** C# / .NET
* **Methodology:** Utilized Harmony/BepInEx to patch methods at runtime, avoiding permanent modification of original game binaries (non-destructive patching).
* **Optimization:** Designed the hook to execute with O(1) complexity during the update loop to ensure zero impact on frame timings or engine latency.

## 📈 Impact

* **Accessibility:** Enabled a "sandbox" mode for players, allowing for deep exploration of the game's mechanics without the pressure of a hard-coded time limit.
* **Portability:** Designed to be compatible across multiple versions of the game engine through robust signature scanning/method targeting.

---
*This project is part of my ongoing research into C# systems integration and runtime code injection.*
