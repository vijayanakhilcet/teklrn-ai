---
title: "Automate"
description: "Automate your development workflows with Teklrn AI"
---

# {% $markdoc.frontmatter.title %}

{% callout type="generic" %}
Automate repetitive tasks, set up AI-powered code reviews, and extend Teklrn AI's capabilities with integrations and MCP servers.
{% /callout %}

## Code Reviews

Automated AI code reviews for every pull request:

- [**Code Reviews**](/docs/automate/code-reviews/overview) â€” AI-powered PR reviews
- Automated analysis on PR open/update
- Customizable review styles (Strict, Balanced, Lenient)
- Focus areas: Security, Performance, Bug Detection, Style, Tests, Documentation

## Agent Manager

Manage and orchestrate multiple AI agents:

- [**Agent Manager**](/docs/automate/agent-manager) â€” Control panel for running agents
- Same providers, settings, and extension features as the sidebar
- Local and cloud session history
- Worktree-isolated and multi-version sessions
- Continue work from branches, PRs, external worktrees, or sidebar sessions

## MCP (Model Context Protocol)

Connect Teklrn AI to external tools and services:

- [**MCP Overview**](/docs/automate/mcp/overview) â€” Introduction to the Model Context Protocol
- [**What is MCP?**](/docs/automate/mcp/what-is-mcp) â€” Understanding MCP architecture
- [**Using MCP in Teklrn AI**](/docs/automate/mcp/using-in-kilo-code) â€” Configuration guide
- [**STDIO & SSE Transports**](/docs/automate/mcp/server-transports) â€” Local and remote server options
- [**MCP vs API**](/docs/automate/mcp/mcp-vs-api) â€” When to use MCP

## Integrations

Connect Teklrn AI with your development tools:

- [**Integrations**](/docs/automate/integrations) â€” Available integrations overview
- GitHub integration for deployments and code reviews
- GitHub Actions for CI/CD workflows
- Custom integrations via MCP

## Extending Teklrn

Customize and extend Teklrn AI's capabilities:

- [**Local Models**](/docs/automate/extending/local-models) â€” Run local AI models
- [**Shell Integration**](/docs/automate/extending/shell-integration) â€” Shell command integration

## Common Automation Patterns

- **PR-triggered reviews** â€” Automatically review code on every pull request
- **Scheduled scans** â€” Run security or code quality scans on a schedule
- **CI/CD integration** â€” Integrate with GitHub Actions and other CI systems
- **Custom MCP servers** â€” Build your own tools and integrations

## Get Started

1. Open the [Agent Manager](/docs/automate/agent-manager) for local automation
2. Configure [MCP servers](/docs/automate/mcp/using-in-kilo-code) for external integrations
3. Enable [Code Reviews](/docs/automate/code-reviews) for your repositories
4. Explore [integrations](/docs/automate/integrations) to connect your toolchain
