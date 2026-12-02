# Architecture Documentation

Technical architecture documentation for the ContinueDev library within the Teklrncode monorepo.

> **Note**: This library is a streamlined extraction from the [Continue](https://github.com/continuedev/continue) project, containing only autocomplete and NextEdit functionality. All GUI, chat, agents, and other features have been removed. It's integrated into Teklrncode as a TypeScript service library at `src/services/continuedev/`.

## Table of Contents

- [System Overview](#system-overview)
- [Component Architecture](#component-architecture)
- [Data Flow](#data-flow)
- [Core Concepts](#core-concepts)
- [Directory Structure](#directory-structure)
- [Extension Points](#extension-points)
- [Design Decisions](#design-decisions)

---

## System Overview

The library is architected as a layered system with clear separation of concerns:

```
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚                    IDE Integration Layer                     â”‚
â”‚              (VSCode, JetBrains, Custom IDEs)                â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
                         â”‚ IDE Interface
                         â”‚
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â–¼â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚                   Provider Layer                             â”‚
â”‚  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”    â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”  â”‚
â”‚  â”‚  CompletionProvider  â”‚    â”‚   NextEditProvider       â”‚  â”‚
â”‚  â”‚  (Autocomplete)      â”‚    â”‚   (Edit Prediction)      â”‚  â”‚
â”‚  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜    â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜  â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¼â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¼â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
              â”‚                            â”‚
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â–¼â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â–¼â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚                    Core Services Layer                       â”‚
â”‚  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â” â”‚
â”‚  â”‚ Context        â”‚  â”‚ LLM         â”‚  â”‚ Configuration   â”‚ â”‚
â”‚  â”‚ Retrieval      â”‚  â”‚ Integration â”‚  â”‚ Management      â”‚ â”‚
â”‚  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜ â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
              â”‚                            â”‚
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â–¼â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â–¼â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚                  Utility & Infrastructure                    â”‚
â”‚  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”  â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â” â”‚
â”‚  â”‚Tree-sitter â”‚  â”‚  Diff    â”‚  â”‚  Caching  â”‚  â”‚ Logging â”‚ â”‚
â”‚  â”‚  (AST)     â”‚  â”‚  Engine  â”‚  â”‚  (LRU)    â”‚  â”‚ Service â”‚ â”‚
â”‚  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜  â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜ â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
```

### Layer Responsibilities

1. **IDE Integration Layer**: Adapts the library to specific IDEs through the `IDE` interface
2. **Provider Layer**: Main entry points for autocomplete and NextEdit features
3. **Core Services Layer**: Shared business logic for context, LLM communication, and configuration
4. **Utility & Infrastructure**: Low-level utilities and infrastructure components

---

## Component Architecture

### Autocomplete Architecture

```mermaid
graph TB
    subgraph "Autocomplete System"
        CP[CompletionProvider]

        subgraph "Input Processing"
            PRE[Prefiltering]
            DEB[Debouncer]
            HELP[HelperVars]
        end

        subgraph "Context Gathering"
            CTX[ContextRetrievalService]
            SNIP[Snippet Retrieval]
            LSP[LSP Integration]
        end

        subgraph "Generation"
            TMPL[Template Rendering]
            STRM[CompletionStreamer]
            LLM[LLM Interface]
        end

        subgraph "Post-Processing"
            FILT[Filtering]
            BRKT[Bracket Matching]
            POST[Postprocessing]
        end

        subgraph "Supporting Services"
            CACHE[LRU Cache]
            LOG[Logging Service]
            MULTI[Multiline Detection]
        end
    end

    CP --> PRE
    PRE --> HELP
    HELP --> CTX
    CTX --> SNIP
    CTX --> LSP
    SNIP --> TMPL
    TMPL --> STRM
    STRM --> LLM
    LLM --> FILT
    FILT --> BRKT
    BRKT --> POST
    POST --> CACHE
    POST --> LOG
    HELP --> MULTI
    DEB --> CP
```

#### Key Components

1. **CompletionProvider** ([`core/autocomplete/CompletionProvider.ts`](core/autocomplete/CompletionProvider.ts))
   - Main orchestrator for autocomplete
   - Coordinates all sub-systems
   - Manages completion lifecycle

2. **ContextRetrievalService** ([`core/autocomplete/context/ContextRetrievalService.ts`](core/autocomplete/context/ContextRetrievalService.ts))
   - Gathers relevant code context
   - Collects recently edited files
   - Retrieves LSP definitions

3. **CompletionStreamer** ([`core/autocomplete/generation/CompletionStreamer.ts`](core/autocomplete/generation/CompletionStreamer.ts))
   - Streams completions from LLM
   - Applies real-time filters
   - Handles abort signals

4. **BracketMatchingService** ([`core/autocomplete/filtering/BracketMatchingService.ts`](core/autocomplete/filtering/BracketMatchingService.ts))
   - Validates bracket balance
   - Tracks bracket context
   - Filters invalid completions

### NextEdit Architecture

```mermaid
graph TB
    subgraph "NextEdit System"
        NEP[NextEditProvider]

        subgraph "Model Providers"
            BASE[BaseNextEditProvider]
            INST[InstinctProvider]
            MERC[MercuryCoderProvider]
            FACT[NextEditProviderFactory]
        end

        subgraph "Edit Calculation"
            CALC[EditableRegionCalculator]
            HIST[DocumentHistoryTracker]
            DIFF[Diff Engine]
        end

        subgraph "Context & Prompts"
            PCTX[Prompt Context Builder]
            PMETA[Prompt Metadata]
            UEDITS[User Edits Capture]
        end

        subgraph "Output Processing"
            EXTRACT[Completion Extraction]
            CURSOR[Cursor Positioning]
            OUTCOME[Outcome Builder]
        end

        subgraph "Supporting Services"
            PREFETCH[Prefetch Queue]
            NLOG[NextEdit Logging]
        end
    end

    NEP --> FACT
    FACT --> BASE
    BASE --> INST
    BASE --> MERC
    NEP --> CALC
    CALC --> HIST
    NEP --> PCTX
    PCTX --> PMETA
    PMETA --> UEDITS
    PCTX --> LLM[LLM Interface]
    LLM --> EXTRACT
    EXTRACT --> DIFF
    DIFF --> CURSOR
    CURSOR --> OUTCOME
    NEP --> PREFETCH
    NEP --> NLOG
```

#### Key Components

1. **NextEditProvider** ([`core/nextEdit/NextEditProvider.ts`](core/nextEdit/NextEditProvider.ts))
   - Main orchestrator for NextEdit
   - Coordinates edit prediction workflow
   - Manages provider selection

2. **BaseNextEditProvider** ([`core/nextEdit/providers/BaseNextEditProvider.ts`](core/nextEdit/providers/BaseNextEditProvider.ts))
   - Abstract base for model-specific providers
   - Defines provider interface
   - Implements common functionality

3. **NextEditEditableRegionCalculator** ([`core/nextEdit/NextEditEditableRegionCalculator.ts`](core/nextEdit/NextEditEditableRegionCalculator.ts))
   - Calculates editable regions
   - Determines edit scope
   - Supports full-file and partial-file modes

4. **DocumentHistoryTracker** ([`core/nextEdit/DocumentHistoryTracker.ts`](core/nextEdit/DocumentHistoryTracker.ts))
   - Tracks document changes over time
   - Captures user edit patterns
   - Provides edit history for context

---

## Data Flow

### Autocomplete Data Flow

```
User Types
    â”‚
    â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  IDE Integration    â”‚
â”‚  â€¢ Captures input   â”‚
â”‚  â€¢ Gets cursor pos  â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Debouncer          â”‚
â”‚  â€¢ Delays request   â”‚
â”‚  â€¢ Prevents spam    â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Prefiltering       â”‚
â”‚  â€¢ Early checks     â”‚
â”‚  â€¢ Security check   â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Context Gathering  â”‚
â”‚  â€¢ File contents    â”‚
â”‚  â€¢ Recent edits     â”‚
â”‚  â€¢ LSP definitions  â”‚
â”‚  â€¢ Snippets         â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Prompt Building    â”‚
â”‚  â€¢ Tokenization     â”‚
â”‚  â€¢ Template render  â”‚
â”‚  â€¢ Token limiting   â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  LLM Generation     â”‚
â”‚  â€¢ Stream request   â”‚
â”‚  â€¢ Token by token   â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Real-time Filter   â”‚
â”‚  â€¢ Stop sequences   â”‚
â”‚  â€¢ Invalid syntax   â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Post-processing    â”‚
â”‚  â€¢ Format clean-up  â”‚
â”‚  â€¢ Bracket match    â”‚
â”‚  â€¢ Cache storage    â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Display to User    â”‚
â”‚  â€¢ Ghost text       â”‚
â”‚  â€¢ Inline display   â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
```

### NextEdit Data Flow

```
User Makes Edit
    â”‚
    â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  History Tracking   â”‚
â”‚  â€¢ Capture change   â”‚
â”‚  â€¢ Store in history â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Trigger Condition  â”‚
â”‚  â€¢ Selection change â”‚
â”‚  â€¢ Edit completion  â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Region Calculation â”‚
â”‚  â€¢ Editable range   â”‚
â”‚  â€¢ Window size      â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Context Building   â”‚
â”‚  â€¢ File contents    â”‚
â”‚  â€¢ Recent edits     â”‚
â”‚  â€¢ User excerpts    â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Prompt Generation  â”‚
â”‚  â€¢ Model-specific   â”‚
â”‚  â€¢ Format context   â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  LLM Prediction     â”‚
â”‚  â€¢ Generate edits   â”‚
â”‚  â€¢ Full response    â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Response Parsing   â”‚
â”‚  â€¢ Extract code     â”‚
â”‚  â€¢ Parse structure  â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Diff Calculation   â”‚
â”‚  â€¢ Myers algorithm  â”‚
â”‚  â€¢ Line-by-line     â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Cursor Positioning â”‚
â”‚  â€¢ Calculate new posâ”‚
â”‚  â€¢ Apply offsets    â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”¬â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
           â”‚
           â–¼
â”Œâ”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”
â”‚  Display Edits      â”‚
â”‚  â€¢ Visual feedback  â”‚
â”‚  â€¢ Jump navigation  â”‚
â””â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”€â”˜
```

---

## Core Concepts

### 1. Context Gathering

Autocomplete and NextEdit both rely on gathering relevant context:

**Context Types**:

- **File Context**: Current file contents, prefix/suffix around cursor
- **Workspace Context**: Recently edited files, open files
- **Semantic Context**: LSP definitions, imports, related code
- **User Context**: Clipboard, recent selections, edit patterns

**Context Retrieval Strategy**:

```typescript
// Prioritized context gathering
1. Current file context (prefix + suffix)
2. Recently edited ranges in current file
3. Recently edited files in workspace
4. LSP definitions at cursor
5. Similar code snippets from workspace
6. Imports and dependencies
```

### 2. Tree-sitter Integration

Tree-sitter provides accurate syntax-aware code analysis:

**Usage**:

- **AST Parsing**: Parse code into syntax trees
- **Code Navigation**: Find definitions, references
- **Context Extraction**: Extract relevant code blocks
- **Syntax Validation**: Validate completions

**Query Files** ([`core/tag-qry/`](core/tag-qry/)):

- Language-specific queries for extracting code structures
- Tag queries for finding definitions, classes, functions
- Used for building code context

### 3. LLM Communication

The library abstracts LLM communication through the `ILLM` interface:

**Supported Operations**:

- **Fill-in-the-Middle (FIM)**: For autocomplete (prefix + suffix â†’ middle)
- **Chat Completion**: For NextEdit (context â†’ predicted edits)
- **Streaming**: Token-by-token generation for real-time filtering

**Provider Implementation**:

```typescript
// LLM providers implement ILLM interface
class OpenAI implements ILLM {
  async *streamFim(prefix: string, suffix: string, signal: AbortSignal) {
    // Call OpenAI API with FIM format
    // Stream tokens back
    for await (const token of stream) {
      yield token
    }
  }
}
```

### 4. Caching Strategy

**LRU Cache** ([`core/autocomplete/util/AutocompleteLruCache.ts`](core/autocomplete/util/AutocompleteLruCache.ts)):

- Caches completions by prefix
- Reduces redundant LLM calls
- Configurable cache size
- Thread-safe implementation

**Cache Key**: Normalized prefix (whitespace-stripped, lowercased)

**Cache Hit Flow**:

```
Request â†’ Check Cache â†’ Hit? â†’ Return Cached
                      â†“ Miss
                    Generate â†’ Store â†’ Return
```

### 5. Diff Algorithm

**Myers Diff** ([`core/diff/myers.ts`](core/diff/myers.ts)):

- Efficient line-by-line diff calculation
- Identifies additions, deletions, unchanged lines
- Used for NextEdit to show predicted changes

**Stream Diff** ([`core/diff/streamDiff.ts`](core/diff/streamDiff.ts)):

- Processes diffs incrementally
- Enables real-time diff display
- Supports partial results

### 6. Filtering & Validation

**Prefiltering** ([`core/autocomplete/prefiltering/`](core/autocomplete/prefiltering/)):

- Checks before LLM call (security, file type)
- Prevents wasted LLM calls

**Real-time Filtering**:

- Stop sequences (end of function, invalid syntax)
- Streaming filters applied token-by-token

**Post-filtering**:

- Bracket matching validation
- Indentation correction
- Remove duplicates

### 7. Multiline Detection

**Algorithm** ([`core/autocomplete/classification/shouldCompleteMultiline.ts`](core/autocomplete/classification/shouldCompleteMultiline.ts)):

- Analyzes cursor context
- Determines if multiline completion is appropriate
- Considers: cursor position, syntax context, previous completions

**Heuristics**:

- Inside empty function: multiline
- After opening brace: multiline
- Middle of line: single line
- Configurable override

---

## Directory Structure

### Detailed Directory Map

```
core/
â”œâ”€â”€ autocomplete/              # Autocomplete feature
â”‚   â”œâ”€â”€ CompletionProvider.ts  # Main orchestrator
â”‚   â”œâ”€â”€ MinimalConfig.ts       # Configuration provider
â”‚   â”œâ”€â”€ types.ts               # Type definitions
â”‚   â”‚
â”‚   â”œâ”€â”€ classification/        # Completion classification
â”‚   â”‚   â””â”€â”€ shouldCompleteMultiline.ts
â”‚   â”‚
â”‚   â”œâ”€â”€ context/              # Context gathering
â”‚   â”‚   â”œâ”€â”€ ContextRetrievalService.ts
â”‚   â”‚   â””â”€â”€ ... (context providers)
â”‚   â”‚
â”‚   â”œâ”€â”€ filtering/            # Completion filtering
â”‚   â”‚   â”œâ”€â”€ BracketMatchingService.ts
â”‚   â”‚   â””â”€â”€ ... (filters)
â”‚   â”‚
â”‚   â”œâ”€â”€ generation/           # LLM completion generation
â”‚   â”‚   â”œâ”€â”€ CompletionStreamer.ts
â”‚   â”‚   â””â”€â”€ ... (generation utils)
â”‚   â”‚
â”‚   â”œâ”€â”€ postprocessing/       # Post-processing
â”‚   â”‚   â””â”€â”€ index.ts
â”‚   â”‚
â”‚   â”œâ”€â”€ prefiltering/         # Pre-filtering
â”‚   â”‚   â””â”€â”€ index.ts
â”‚   â”‚
â”‚   â”œâ”€â”€ snippets/             # Code snippet retrieval
â”‚   â”‚   â”œâ”€â”€ index.ts
â”‚   â”‚   â””â”€â”€ types.ts
â”‚   â”‚
â”‚   â”œâ”€â”€ templating/           # Prompt templates
â”‚   â”‚   â””â”€â”€ index.ts
â”‚   â”‚
â”‚   â””â”€â”€ util/                 # Autocomplete utilities
â”‚       â”œâ”€â”€ AutocompleteDebouncer.ts
â”‚       â”œâ”€â”€ AutocompleteLruCache.ts
â”‚       â”œâ”€â”€ AutocompleteLoggingService.ts
â”‚       â”œâ”€â”€ HelperVars.ts
â”‚       â””â”€â”€ types.ts
â”‚
â”œâ”€â”€ nextEdit/                 # NextEdit feature
â”‚   â”œâ”€â”€ NextEditProvider.ts   # Main provider
â”‚   â”œâ”€â”€ NextEditProviderFactory.ts
â”‚   â”œâ”€â”€ NextEditEditableRegionCalculator.ts
â”‚   â”œâ”€â”€ DocumentHistoryTracker.ts
â”‚   â”œâ”€â”€ NextEditPrefetchQueue.ts
â”‚   â”œâ”€â”€ NextEditLoggingService.ts
â”‚   â”œâ”€â”€ types.ts
â”‚   â”œâ”€â”€ utils.ts
â”‚   â”‚
â”‚   â”œâ”€â”€ providers/            # Model-specific providers
â”‚   â”‚   â”œâ”€â”€ BaseNextEditProvider.ts
â”‚   â”‚   â”œâ”€â”€ InstinctNextEditProvider.ts
â”‚   â”‚   â””â”€â”€ MercuryCoderNextEditProvider.ts
â”‚   â”‚
â”‚   â””â”€â”€ diff/                 # Diff utilities for NextEdit
â”‚       â””â”€â”€ diff.ts
â”‚
â”œâ”€â”€ llm/                      # LLM integration
â”‚   â”œâ”€â”€ index.ts
â”‚   â”œâ”€â”€ messages.ts           # Message formatting
â”‚   â”œâ”€â”€ countTokens.ts        # Token counting
â”‚   â”‚
â”‚   â””â”€â”€ llms/                 # LLM implementations
â”‚       â”œâ”€â”€ OpenAI.ts
â”‚       â””â”€â”€ ... (other providers)
â”‚
â”œâ”€â”€ diff/                     # Diff algorithms
â”‚   â”œâ”€â”€ myers.ts              # Myers diff algorithm
â”‚   â”œâ”€â”€ streamDiff.ts         # Streaming diff
â”‚   â””â”€â”€ util.ts               # Diff utilities
â”‚
â”œâ”€â”€ util/                     # Shared utilities
â”‚   â”œâ”€â”€ treeSitter.ts         # Tree-sitter integration
â”‚   â”œâ”€â”€ text.ts               # Text manipulation
â”‚   â”œâ”€â”€ history.ts            # History management
â”‚   â”œâ”€â”€ withExponentialBackoff.ts
â”‚   â””â”€â”€ ... (other utilities)
â”‚
â”œâ”€â”€ indexing/                 # Code indexing
â”‚   â”œâ”€â”€ ignore.ts             # .continueignore handling
â”‚   â”œâ”€â”€ continueignore.ts     # Ignore pattern parsing
â”‚   â””â”€â”€ ... (indexing utils)
â”‚
â”œâ”€â”€ fetch/                    # HTTP utilities
â”‚   â”œâ”€â”€ fetch.ts              # Fetch wrapper
â”‚   â”œâ”€â”€ stream.ts             # Stream handling
â”‚   â””â”€â”€ ... (fetch utilities)
â”‚
â”œâ”€â”€ tag-qry/                  # Tree-sitter queries
â”‚   â”œâ”€â”€ tree-sitter-typescript-tags.scm
â”‚   â”œâ”€â”€ tree-sitter-python-tags.scm
â”‚   â””â”€â”€ ... (language queries)
â”‚
â””â”€â”€ vscode-test-harness/      # VSCode integration example
    â”œâ”€â”€ src/
    â”‚   â”œâ”€â”€ VsCodeIde.ts      # IDE implementation
    â”‚   â”œâ”€â”€ autocomplete/     # Autocomplete integration
    â”‚   â”‚   â”œâ”€â”€ completionProvider.ts
    â”‚   â”‚   â”œâ”€â”€ GhostTextAcceptanceTracker.ts
    â”‚   â”‚   â””â”€â”€ ...
    â”‚   â””â”€â”€ activation/       # NextEdit UI managers
    â”‚       â”œâ”€â”€ NextEditWindowManager.ts
    â”‚       â”œâ”€â”€ JumpManager.ts
    â”‚       â””â”€â”€ SelectionChangeManager.ts
    â””â”€â”€ test/                 # Integration tests
        â”œâ”€â”€ ContinueCompletionProvider.vitest.ts
        â”œâ”€â”€ GhostTextAcceptanceTracker.vitest.ts
        â””â”€â”€ ... (test files)
```

---

## Extension Points

The library is designed to be extensible at multiple levels:

### 1. Custom IDE Integration

Implement the `IDE` interface to integrate with any editor:

```typescript
class MyCustomIDE implements IDE {
  async readFile(filepath: string): Promise<string> {
    // Your implementation
  }

  async getWorkspaceDirs(): Promise<string[]> {
    // Your implementation
  }

  // ... implement all required methods
}
```

**Key Methods to Customize**:

- File I/O operations
- Editor state queries
- Code navigation
- UI interactions

### 2. Custom LLM Providers

Implement the `ILLM` interface for custom LLM backends:

```typescript
class MyCustomLLM implements ILLM {
  async *streamFim(prefix: string, suffix: string, signal: AbortSignal) {
    // Stream from your LLM
    for await (const token of yourLLMStream(prefix, suffix)) {
      yield token
    }
  }

  // ... implement other methods
}
```

**Supported LLM Operations**:

- Fill-in-the-middle (FIM) for autocomplete
- Chat completions for NextEdit
- Token counting
- Model listing

### 3. Custom Context Providers

Extend context gathering with custom providers:

```typescript
class CustomContextProvider {
  async getContext(filepath: string, position: Position): Promise<string> {
    // Fetch custom context (e.g., from a database, API)
    return customContext
  }
}
```

**Integration Point**: Modify `ContextRetrievalService` to include custom providers

### 4. Custom Filtering

Add custom filters to the completion pipeline:

```typescript
function customFilter(completion: string, context: HelperVars): boolean {
  // Return false to reject completion
  return isValid(completion)
}
```

**Integration Point**: Add to `CompletionStreamer` filter chain

### 5. Custom NextEdit Providers

Create model-specific NextEdit providers:

```typescript
class CustomNextEditProvider extends BaseNextEditProvider {
  async generatePrompts(context: ModelSpecificContext): Promise<Prompt[]> {
    // Build custom prompts for your model
  }

  extractCompletion(message: string): string {
    // Extract completion from model response
  }

  // ... implement other required methods
}
```

**Registration**:

```typescript
// Add to NextEditProviderFactory
NextEditProviderFactory.registerProvider("my-model", CustomNextEditProvider)
```

---

## Design Decisions

### 1. Why MinimalConfigProvider?

**Problem**: Original Continue used a complex config system with YAML parsing, control-plane integration, and profile management.

**Solution**: Created `MinimalConfigProvider` with hardcoded defaults.

**Benefits**:

- No external dependencies on config infrastructure
- Simple, understandable configuration
- Easy to extend with runtime options
- Maintains API compatibility with original system

### 2. Why Separate Autocomplete and NextEdit?

**Reasoning**:

- Different trigger conditions (typing vs. selection)
- Different LLM requirements (FIM vs. chat)
- Different UI patterns (ghost text vs. diff display)
- Independent feature evolution

**Implementation**: Separate providers that can be used together or independently

### 3. Why Stream Completions?

**Benefits**:

- Real-time filtering (stop invalid completions early)
- Better UX (show partial results)
- Reduced latency perception
- Efficient resource usage (can abort early)

**Trade-off**: More complex implementation vs. simpler batch processing

### 4. Why Tree-sitter over Regex?

**Benefits**:

- Accurate syntax understanding
- Language-agnostic queries
- Reliable code structure extraction
- Better context quality

**Trade-off**: Additional dependency, but worth it for accuracy

### 5. Why LRU Cache?

**Reasoning**:

- Completions often repeat (typing patterns)
- Limited memory footprint with LRU eviction
- Thread-safe for concurrent requests
- Significant latency improvement

**Configuration**: Cache size configurable via `TabAutocompleteOptions`

### 6. Why Abstract IDE Interface?

**Benefits**:

- IDE-agnostic core library
- Easy testing with mock IDEs
- Clear integration contract
- Multiple IDE support

**Trade-off**: Some IDE-specific optimizations harder to implement

### 7. Why Model-Specific NextEdit Providers?

**Reasoning**:

- Different models require different prompt formats
- Model-specific post-processing needs
- Allows fine-tuning per model
- Extensible for future models

**Pattern**: Factory pattern with model detection

---

## Testing Strategy

### Test Organization

```
core/
â”œâ”€â”€ **/*.test.ts          # Jest unit tests (legacy)
â”œâ”€â”€ **/*.vitest.ts        # Vitest unit tests (current)
â””â”€â”€ vscode-test-harness/
    â””â”€â”€ test/
        â””â”€â”€ *.vitest.ts   # Integration tests
```

### Test Coverage

- **Autocomplete**: ~400 unit tests
  - Context gathering
  - Filtering logic
  - Generation pipeline
  - Caching behavior
- **NextEdit**: ~46 unit tests
  - Edit prediction
  - Diff calculation
  - Model providers
  - Region calculation
- **Integration**: 86 tests
  - VSCode integration patterns
  - UI managers
  - Acceptance tracking

### Test Utilities

**Mock Factories** ([`core/autocomplete/util/completionTestUtils.ts`](core/autocomplete/util/completionTestUtils.ts)):

- Create mock IDE implementations
- Generate test contexts
- Build sample completions

---

## Performance Characteristics

### Latency Breakdown

**Typical Autocomplete Request**:

```
Total: 200-500ms
â”œâ”€â”€ Debounce wait: 150ms
â”œâ”€â”€ Context gathering: 10-30ms
â”œâ”€â”€ Prompt building: 5-10ms
â”œâ”€â”€ LLM call: 50-200ms
â””â”€â”€ Post-processing: 5-10ms
```

**Typical NextEdit Request**:

```
Total: 500-2000ms
â”œâ”€â”€ Region calculation: 10-20ms
â”œâ”€â”€ Context building: 20-50ms
â”œâ”€â”€ LLM call: 400-1800ms
â””â”€â”€ Diff calculation: 10-50ms
```

### Optimization Strategies

1. **Caching**: Reduces repeated LLM calls
2. **Debouncing**: Prevents excessive requests
3. **Incremental Processing**: Stream and filter in real-time
4. **Parallel Operations**: Context gathering happens concurrently
5. **Early Termination**: Prefiltering rejects before LLM call

---

## Security Considerations

### Input Validation

- File path sanitization
- Security concern detection (`isSecurityConcern`)
- Ignore patterns (`.continueignore`)

### LLM Communication

- API key handling (not stored in library)
- HTTPS enforcement
- Request timeouts
- Abort signal support

### Code Execution

- No eval() or similar dangerous operations
- Sandboxed LLM responses
- Validation before applying edits

---

## Future Enhancements

Potential areas for extension:

1. **Multi-model Support**: Ensemble predictions from multiple models
2. **Learning from Feedback**: Adapt to user accept/reject patterns
3. **Cross-file NextEdit**: Predict edits across multiple files
4. **Semantic Search**: Better context retrieval using embeddings
5. **Incremental Parsing**: Update AST incrementally for better performance
6. **Collaborative Filtering**: Learn from other users' patterns (privacy-preserving)

---

## See Also

- [README.md](README.md) - Project overview
- [API_REFERENCE.md](API_REFERENCE.md) - Detailed API documentation
- [EXAMPLES.md](EXAMPLES.md) - Usage examples
- [VSCode Test Harness](core/vscode-test-harness/) - Integration example
