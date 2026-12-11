# HedgeLifecyclePlatform

A .NET 9 (C# 13) platform that manages the hedging lifecycle for RILA (Registered Index-Linked Annuity) contracts. For each run, it groups active contracts into option tranches, sizes the hedge for each tranche, and calculates the notional change against the previous run so rehedging can be driven from it.

## How a run works

1. `PlatformOrchestrator` builds a `HedgingEngineContext`. This holds the run request, the existing contracts, and the existing tranches.
2. The orchestrator resolves an `IHedgingEngine` for the strategy type. Today that is `RILAHedgingEngine`.
3. **Step 1/2:** `TrancheBuilder` groups active contracts by index, effective date, maturity, cap rate, and buffer rate. For each group, it calculates the bond cost, the insurance spread, the option budget, and the cap and buffer strikes. Strikes are fixed from the contracts' `InitialSpot` (the index level on the effective date), which must agree across the group. The run-date closing spot is stored on the tranche as `RefSpot` for valuation only.
4. **Step 2/2:** The engine matches rebuilt tranches to existing ones on `TrancheId` (effective date, index, maturity, cap, buffer). It sets `NettingNotional` to the difference. Existing tranches with no active contracts left are added back to `RebuiltTranches` with `Notional` = 0 and `NettingNotional` = -prior notional; the maturity date tells downstream whether that is an unwind or an expiry.
5. The engine returns a `HedgingEngineResult` with status, metrics, messages, and warnings.

## Solution layout

| Project | Responsibility |
|---|---|
| `HedgeLifecyclePlatform.Core` | Models, interfaces, and repositories. Repositories are the only layer that talks to data. |
| `HedgeLifecyclePlatform.BusinessLogic` | Orchestrators, engines, tranche building, and providers. |
| `HedgeLifecyclePlatform.CompositionRoot` | Builds the Autofac container (`ContainerBootstrapper`) and wires the other projects together. |

Data flows in one direction:

Data source -> Core (Repository) -> BusinessLogic (Provider) -> Engine / Orchestrator

- **Repositories** (`Core/Repositories`) fetch and persist data and contain no business rules.
- **Providers** (`BusinessLogic/Providers`) call repositories and apply business rules such as normalization and validation.
- **Interfaces** live under `Core/Interfaces`, grouped by role (`Engines`, `Orchestrators`, `Providers`, `Repositories`, `Tranche`).

## Key components

| Component | Purpose |
|---|---|
| `PlatformOrchestrator` | Entry point for a run (`Run()`). Builds the context and invokes the engine. |
| `RILAHedgingEngine` | Runs the two steps above and builds the result. |
| `TrancheBuilder` | Turns active contracts into `OptionTranche` objects. |
| `ContractProvider` | Supplies `RILAContract` data for an as-of date. |
| `TrancheProvider` | Supplies existing `OptionTranche` data for an as-of date. |
| `OptionDataProvider` | Supplies `OptionChain` data by symbol or list of symbols, optionally on a specific exchange. |

## Getting started

### Prerequisites

- .NET 9 SDK
- Visual Studio 2022 (17.12 or later) or the `dotnet` CLI

### Build

To build the project, run the following command:

```dotnetcli
dotnet build
```

### Configuration

- Logging uses **log4net**. Loggers are created with `LogCreator.GetLogger(typeof(T))`.
- Dependency injection uses **Autofac**. `ContainerBootstrapper` in `HedgeLifecyclePlatform.CompositionRoot` scans the `BusinessLogic` and `Core` assemblies with `RegisterAssemblyTypes(...).AsImplementedInterfaces()`. Every public concrete class is registered automatically as the interfaces it implements, so new providers, repositories, and engines need no manual registration.
- Types must be `public` to be picked up by the scan. `internal` classes are skipped.
- The container also registers a `Func<string, IHedgingEngine>` factory. It maps a strategy name to the engine whose class name is the strategy name plus `HedgingEngine` (for example, `RILA` resolves to `RILAHedgingEngine`).

## Current status

- The repository classes are stubs. They log a warning and return empty results until real data access is added.
- `ClosingSpots` in the run request is not yet populated from `OptionDataProvider`. A missing closing spot leaves `RefSpot` null; it does not block the build.
- `TrancheBuilder` throws if a tranche's contracts are missing `InitialSpot` or disagree on it.

## Conventions

- Each class has a static log4net `_log` field and logs the start and completion of significant steps with relevant identifiers (for example, `RequestId`).
- Index and symbol values are normalized with `Trim().ToUpperInvariant()`.
- Repositories do not contain business rules. Providers do not contain data access.
- To add a new strategy, create a public class named `<Strategy>HedgingEngine` that implements `IHedgingEngine` in the `BusinessLogic` assembly. The Autofac scan and the engine factory pick it up by naming convention.

## Additional Information

For more detailed information about the architecture and design decisions, please refer to the [Architecture Document](link-to-architecture-document) (if available). Contributions are welcome! Please see the [Contributing Guidelines](link-to-contributing-guidelines) for more information on how to get involved.