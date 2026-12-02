# @kilocode/teklrn-gateway

Unified Teklrn Gateway package for OpenCode providing authentication, AI provider integration, and API access.

## Features

- **Authentication**: Device authorization flow for Teklrn Gateway
- **AI Provider**: OpenRouter-based provider with Teklrn Gateway integration
- **API Integration**: Profile, balance, and model management
- **TUI Helpers**: Utilities for terminal UI components

## Installation

```bash
bun add @kilocode/teklrn-gateway
```

## Usage

### Plugin Registration

```typescript
import { TeklrnAuthPlugin } from "@kilocode/teklrn-gateway"

// Register with OpenCode
const plugins = [TeklrnAuthPlugin]
```

### Provider Usage

```typescript
import { createTeklrn } from "@kilocode/teklrn-gateway"

const provider = createTeklrn({
  kilocodeToken: process.env.TEKLRNCODE_API_KEY,
  kilocodeOrganizationId: "org-123",
})

const model = provider.languageModel("anthropic/claude-sonnet-4")
```

### API Access

```typescript
import { fetchProfile, fetchBalance } from "@kilocode/teklrn-gateway"

const profile = await fetchProfile(token)
const balance = await fetchBalance(token)
```

## License

MIT
