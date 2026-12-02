---
title: "Overview"
description: "Teklrn Desktop brings Teklrn's agents to your machine, uniting coding, notebooks, terminals, git, and local models all in one place."
---

# Overview

{% callout type="generic" %}
Teklrn Desktop is a desktop application that puts an agentic AI chat next to the tools you already use to write code and analyze data science notebooks. From a single conversation, you can ask the agent to write and edit code, create Python environments, explore data in notebooks, review git changes, and more.
{% /callout %}

## What you can do

- Create workspaces that use one or more folders on your machine.
- Chat with an AI agent scoped to a workspace.
- Explore and visualize data in interactive Python notebooks next to your chat and let the agent build, run, and iterate on them with you.
- Put the agent to work in your workspace: edit files, run terminal commands, review git changes, and browse the web, all from the conversation.
- Run models locally or connect to hosted providers through the [Teklrn Gateway](/docs/gateway).
- Manage conda environments and packages without leaving the app.

## How it works

Teklrn Desktop runs on the same agent engine as the rest of Teklrn. It starts a local copy of the [Teklrn CLI](/docs/code-with-ai/platforms/cli) on your machine and drives it through a chat interface, so your sessions use the same runtime that powers the CLI and the [VS Code extension](/docs/code-with-ai/platforms/vscode).

Because the app is model-agnostic, you decide where inference happens. Connect hosted models through the [Teklrn Gateway](/docs/gateway), bring your own provider API keys, or [run models locally](/docs/desktop/features/local-inference). You're never locked into a single provider and can choose which model works best for your current task.

## Where to go next

- [Installation](/docs/desktop/installation) â€” Install Teklrn Desktop on your machine.
- [Quickstart](/docs/desktop/quickstart) â€” Open a workspace and start your first chat.
- [What you can ask](/docs/desktop/what-you-can-ask) â€” Example prompts mapped to capabilities.
- [Features](/docs/desktop/features) â€” The capabilities available via chat.
- [General settings](/docs/desktop/settings/general) â€” your account, appearance, and app preferences.
- [AI settings](/docs/desktop/settings/ai) â€” AI providers, agent behavior, and local models.