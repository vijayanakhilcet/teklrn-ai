---
title: "Using Teklrn for Free"
description: "How to use Teklrn AI for free â€” Auto Free, finding free models, autocomplete costs, and free background tasks"
---

# Using Teklrn for Free

Teklrn AI supports free models for coding and background tasks. Autocomplete through your own Mistral account depends on that account's included usage and limits.

## Where Teklrn Uses Models

1. **Agentic interactions** â€” Conversations with coding agents in IDE extensions (VS Code, JetBrains), CLI, and cloud services like Code Reviewer
2. **Autocomplete** â€” In-editor code completions as you type (IDE extensions only)
3. **Background tasks** â€” Automatic session titles and context summarization

Each of these consumes credits by default. To avoid charges, choose free models where available and keep autocomplete within your provider's free allowance, or disable it.

## Free Agentic Usage

Teklrn provides free models for coding tasks through the Teklrn Gateway and partner providers.

### Auto Free

The easiest way to get started is [**Auto Free**](/docs/code-with-ai/agents/auto-model) (`teklrn-auto/free`). This is a Teklrn-provided model tier that automatically routes your requests to the best available free models â€” no configuration needed.

{% callout type="warning" title="Data handling for Auto Free" %}
Auto Free may route your requests to providers that log prompts and outputs and use them to improve their services. Do not submit personal or confidential data when using Auto Free. In particular, it may route to NVIDIA's free endpoints.

For NVIDIA free endpoints (Super/Ultra/etc): Trial use only - do not submit personal or confidential data. Your use is logged for security purposes and to improve NVIDIA products and services. The logged session data for improvement purposes is not linked to your identity or any persistent identifier. For more information about our data processing practices, see our [Privacy Policy](https://www.nvidia.com/en-us/about-nvidia/privacy-policy/). By interacting with this endpoint, you consent to our collection, recording, and use of such information and the [NVIDIA API Trial Terms of Service](https://assets.ngc.nvidia.com/products/api-catalog/legal/NVIDIA%20API%20Trial%20Terms%20of%20Service.pdf).
{% /callout %}

### Finding Other Free Models

You can also browse and select individual free models. In the model picker, type `free` to filter the list â€” free models are clearly labeled across all platforms.

**In the IDE Extensions (VS Code, JetBrains):**

1. Click on the current model below the chat window
2. Type `free` in the search box
3. Select any model labeled "(free)"

**In the CLI:**

1. Run `teklrn` to open the CLI
2. Use the `/models` command
3. Type `free` to filter the list

{% callout type="note" %}
Some free models may be rate limited by the upstream provider. If you hit a rate limit, try switching to a different free model.
{% /callout %}

### Cloud Tasks

Teklrn's cloud services, including Code Reviewer, also support free models. Select any model labeled "(free)" in the model dropdown when configuring a cloud task.

{% callout type="tip" %}
Available free models change over time as Teklrn partners with different inference providers. Subscribe to our blog or join our [Discord](https://teklrn.ai/discord) for updates.
{% /callout %}

## Autocomplete costs

Teklrn's autocomplete feature provides AI-powered code completions as you type in IDE extensions.

By default, autocomplete routes through the Teklrn provider and uses credits. If you run out of credits without a free alternative configured, autocomplete stops working â€” but your main coding workflow is unaffected.

### Use your own Mistral account

Add a standard Mistral Studio API key under **Mistral AI** via **BYOK (Bring Your Own Key)** on Teklrn Gateway. Codestral autocomplete then uses your Mistral account instead of Teklrn credits. Mistral's plan, usage limits, and pay-as-you-go settings determine whether requests incur charges. BYOK does not guarantee free autocomplete.

See the [Mistral Setup Guide](/docs/code-with-ai/features/autocomplete/mistral-setup) for step-by-step instructions.

## Free Background Tasks

Teklrn uses a small model in the background for tasks like session titling. By default this is Auto Small, which consumes credits. If the small model is unavailable, Teklrn falls back to your primary model â€” which may also consume credits if it's a paid model.

To avoid credit usage for background tasks, set the small model to a free model:

**In the VS Code extension:** Go to **Settings â†’ Models** and change the small model to any free model.

**In the CLI:** Set the `small_model` parameter in `~/.config/teklrn/config.json`:

```json
{
  "small_model": "your-preferred-free-model"
}
```

Replace `your-preferred-free-model` with any free model from the model picker.

## Related Resources

- [Auto Model](/docs/code-with-ai/agents/auto-model) â€” Smart model routing including the free tier
- [Mistral Setup Guide](/docs/code-with-ai/features/autocomplete/mistral-setup) â€” Configure autocomplete with your Mistral account
- [Autocomplete](/docs/code-with-ai/features/autocomplete) â€” Full autocomplete documentation
- [CLI Documentation](/docs/code-with-ai/platforms/cli) â€” Complete CLI reference
