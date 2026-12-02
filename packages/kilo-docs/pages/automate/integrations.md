---
title: "Integrations"
description: "Overview of Teklrn AI integrations"
---

# Teklrn AI Integrations

Teklrn Integrations lets you connect GitHub or GitLab for repository workflows and DoltHub for Dolt-versioned data. Once connected, Teklrn can access authorized resources securely, enabling features like **Code Reviews**, **Cloud Agents**, **Teklrn Deploy**, and data workflows through **Teklrn Connect**.

## Supported Platforms

| Platform | Integration Type | Details |
|---|---|---|
| GitHub | GitHub App | [GitHub Setup](#connecting-github) |
| GitLab | OAuth or PAT | [GitLab Setup](#connecting-gitlab) |
| DoltHub | OAuth | [DoltHub Setup](#connecting-dolthub) |

## What You Can Do With Integrations

- **Connect GitHub, GitLab, or DoltHub to Teklrn AI** in a few clicks
- **Enable advanced features** like Cloud Agents, Code Reviews, and Teklrn Deploy
- **Authorize GitHub or GitLab repository access** so Teklrn can analyze and work with your code
- **Query Dolt-versioned data** and authorize DoltHub access for Gas Town Wasteland

## Prerequisites

Before connecting:

- You must have a **GitHub** or **GitLab** account.
- For GitHub: You need permission to install GitHub Apps for the repositories you want Teklrn to access.
- For GitLab: You need **Maintainer** role (or higher) on the projects you want to connect.
- For DoltHub: You need a DoltHub account to authorize the OAuth connection.
- For a Teklrn organization, adding a GitHub integration requires the **Owner** or **Admin** role, in addition to permission to install the app on GitHub.

---

## Connecting GitHub

### 1. Open the Integrations Page

Go to your **Personal** or **Organization Dashboard**, and navigate to the [Integrations](https://app.kilo.ai/integrations) tab.

### 2. Start the Connection Flow

1. Click **Configure** on the GitHub panel.
2. You'll be redirected to GitHub to authorize the **TeklrnConnect** App.
3. Select the GitHub account or organization you want to connect.

### 3. Choose Repository Access

GitHub will ask which repositories you want Teklrn to access:

- **All repositories** (recommended if you plan to use Cloud Agents or Deploy across multiple projects)
- **Only selected repositories** (choose specific repos)

Click **Install & Authorize** to continue.

### 4. Complete Authorization

Once approved:

- You'll return to the Teklrn Integrations page.
- GitHub will show a **Connected** status.
- Your Teklrn workspace can now access GitHub repositories securely.

---

## Connecting GitLab

You can connect GitLab using **OAuth** or a **Personal Access Token (PAT)**. Both **GitLab.com** and **self-hosted GitLab instances** are supported.

{% tabs %}
{% tab label="OAuth (GitLab.com)" %}

1. Go to the **Integrations** page:
   - **Personal**: [app.kilo.ai/integrations/gitlab](https://app.kilo.ai/integrations/gitlab)
   - **Organization**: Your organization â†’ Integrations â†’ GitLab
2. Click **Connect GitLab**
3. Authorize the application on GitLab
4. You'll be redirected back to Teklrn with the connection active

{% /tab %}
{% tab label="OAuth (Self-Hosted)" %}

For self-hosted GitLab instances using OAuth, you need to register an OAuth application first:

1. In your GitLab instance, go to **Admin Area â†’ Applications** (or **User Settings â†’ Applications**)
2. Create a new application:
   - **Name**: `Teklrn AI`
   - **Redirect URI**: `https://app.kilo.ai/api/integrations/gitlab/callback`
   - **Scopes**: `api`, `read_user`, `read_repository`, `write_repository`
   - **Confidential**: Yes
3. Copy the **Application ID** and **Secret**
4. In Teklrn, go to the GitLab integration page
5. Enter your **Instance URL**, **Client ID**, and **Client Secret**
6. Click **Connect** and authorize

{% /tab %}
{% tab label="Personal Access Token" %}

1. In GitLab, go to **User Settings â†’ Access Tokens**
2. Create a token with the `api` scope
3. Copy the token
4. In Teklrn, go to the GitLab integration page
5. Paste the token (and enter your Instance URL for self-hosted)
6. Click **Connect**

> PAT tokens cannot be refreshed automatically. When your token expires, create a new one in GitLab and reconnect in Teklrn.

{% /tab %}
{% /tabs %}

---

## Connecting DoltHub

Use the DoltHub integration page to connect your DoltHub account. Teklrn uses this OAuth connection for [Teklrn Connect](/docs/code-with-ai/platforms/teklrn-connect) and as the default auth method for [Gas Town Wasteland](/docs/code-with-ai/gastown/wasteland).

1. Go to the **Integrations** page:
   - **Personal**: [app.kilo.ai/integrations/dolthub](https://app.kilo.ai/integrations/dolthub)
   - **Organization**: Your organization â†’ Integrations â†’ DoltHub
2. Click **Connect DoltHub**.
3. Approve Teklrn on DoltHub.
4. Return to Teklrn and confirm DoltHub shows a **Connected** status.

{% image src="/docs/img/integrations/dolthub/connect.png" alt="DoltHub integration page before OAuth connection" width="900" caption="DoltHub integration page in Teklrn" /%}

{% image src="/docs/img/integrations/dolthub/authorize.png" alt="DoltHub OAuth authorization screen for Teklrn" width="700" caption="DoltHub OAuth authorization screen" /%}

{% image src="/docs/img/integrations/dolthub/connected.png" alt="Connected DoltHub integration page showing api_read_write permission" width="900" caption="Connected DoltHub integration" /%}

To remove the connection, click **Disconnect** from the DoltHub integration page.

---

## What Happens After Connecting

Once your integrations are connected, the following features are enabled in Teklrn:

### Cloud Agents

- Run Teklrn AI in the cloud from any device
- Auto-create branches and push work continuously
- Work from anywhere while keeping your repo in sync

### Code Reviews

- Automated AI review on every pull request or merge request
- Consistent feedback based on your team's standards
- See the [Code Reviews guide](/docs/automate/code-reviews/overview) for setup

### Teklrn Deploy

- Deploy Next.js 14 & 15 apps directly from Teklrn
- Trigger rebuilds automatically on push
- Manage deployment logs and history

### DoltHub data access

- Query Dolt-versioned databases from your workspace
- Use DoltHub alongside GitHub or GitLab when a workflow also needs repository access
- Authorize Gas Town Wasteland to fork commons databases, push claims and evidence, and manage DoltHub PRs. Wasteland also supports an advanced API token option when OAuth is not available.

### Bitbucket

Organization accounts can connect Bitbucket Cloud and select its repositories when starting [Cloud Agent sessions](/docs/code-with-ai/platforms/cloud-agent) on the web or in the mobile app. Connect Bitbucket from your organization's **Integrations** page. Bitbucket is not available for personal accounts.

---

## Managing or Removing the Integration

### GitHub

An organization Owner or Admin can connect multiple GitHub organizations. Click **Add organization** and repeat the installation flow. Each installation has its own connection status, repository scope, selected repository list, and management actions. Personal accounts use a single GitHub connection.

From the **Integrations** page, click "Manage on GitHub" to:

- View the GitHub account you connected
- Update which repositories Teklrn has access to
- Disconnect GitHub entirely
- Reauthorize the app if permissions change

### GitLab

From the **Integrations** page:

- Click **Disconnect** to remove the GitLab connection
- Your tokens are cleared, but webhook configuration is preserved so reconnecting restores your setup

> Disconnecting from Teklrn does not revoke OAuth tokens on GitLab's side. You can manually revoke them from **GitLab â†’ User Settings â†’ Applications â†’ Authorized Applications**.

### DoltHub

From the **Integrations** page, open DoltHub to:

- View the connected status
- View granted permissions
- Disconnect DoltHub from Teklrn

---

## Troubleshooting

### GitHub

**"I don't see my repositories."**
Ensure the TeklrnConnect App is installed for the correct GitHub org and that repo access includes the repositories you need.

**"My organization blocks third-party apps."**
You may need an admin to approve installing GitHub Apps.

**"Cloud Agents or Deploy can't access my repo."**
Revisit the GitHub app settings and confirm the app has the correct repo scope.

### GitLab

**"No projects listed after connecting."**
Click the refresh button to sync projects from GitLab. Ensure your GitLab account has access to the projects you expect.

**"Permission denied" errors.**
You need **Maintainer role** on the GitLab project for webhook and bot token creation.

**"Token expired."**

- **OAuth**: Tokens refresh automatically. If refresh fails, reconnect from the integration page.
- **PAT**: Create a new token in GitLab and reconnect in Teklrn.

**"Self-hosted connection issues."**

- Verify your instance URL is accessible from the internet
- Ensure HTTPS is configured
- Check that OAuth application scopes include all required scopes
- Verify the redirect URI matches: `https://app.kilo.ai/api/integrations/gitlab/callback`
