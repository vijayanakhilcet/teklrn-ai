---
title: "General settings"
description: "Manage the app version, your accounts, appearance, notifications, conda environments, notebooks, privacy, and keyboard shortcuts in Teklrn Desktop."
---

# General settings

Open settings from the gear at the bottom of the sidebar, and use the search box at the top to filter them. The **General** settings cover the app version and logs, your accounts, appearance, notifications, conda environments, notebooks, privacy, and keyboard shortcuts.

## About

The **About** section shows the app's version and manages updates:

- **Version** â€” the build you're running and its update status. On macOS and Windows, when a newer build has downloaded, it reads *Version X is ready to install*. On Linux, when one is available, it reads *Version X is available to download* and shows a **Download** button that opens the new `.deb` package in your browser. Otherwise use **Check for updates** to look for one.
- **Support** â€” information to include when you contact support:
  - **Application logs** â€” shows the path to the app's log file. Select **Show in Finder** (macOS), **Show in File Explorer** (Windows), or **Show in File Manager** (Linux) to find it.
  - **Teklrn config** â€” shows the path to your global Teklrn config file (for example `~/.config/teklrn/kilo.json`), with the same button. If you haven't created one, it reads *No global config file has been created yet.*
- **Legal**:
  - **Third-party notices** â€” select **View** to read the licenses of the third-party software Teklrn Desktop includes.
  - **Terms of service** â€” select **View** to open Teklrn's [terms of service](https://teklrn.ai/terms) in your browser.
  - **Chromium** â€” select **Show in Finder** (macOS), **Show in File Explorer** (Windows), or **Show in File Manager** (Linux) to find Chromium's notices.

When an update is ready, select **Restart to update**, then **Install and restart**, to relaunch and apply it. The sidebar also shows **Restart to update** (on Linux, **Update available**, which opens **About**). When release notes are available, the **About** section also shows a **What's changed** section for the update; notes from earlier versions are labeled with their version. See [Updates](/docs/desktop/installation#updates).

## Account

The **Account** section manages the accounts Teklrn Desktop signs in to.

**Teklrn** â€” when you're signed in, it shows your account email, your **Available balance** (with a refresh), an **Organization** selector if you belong to an organization, and **Top up** and **Teklrn Dashboard** links. Personal accounts also see Teklrn Pass usage or a **Get Teklrn Pass** link. See [Usage & Billing](/docs/gateway/usage-and-billing) for how organizations and balances work.

**Anaconda** â€” sign in to browse and download models from the [Anaconda model catalog](/docs/desktop/settings/ai#model-catalog), and to install packages from authenticated channels like main-x. The row reads **Not signed in.** or **Signed in as** followed by your email. Select **Sign in** and complete the sign-in in your browser; the button reads **Waiting for browserâ€¦** until you do, and **Cancel** stops the sign-in. Select **Sign out** to sign out.

Your Anaconda account is separate from your Teklrn account. Teklrn Desktop stores your Anaconda credentials where conda and the Anaconda CLI read them, so signing in with `anaconda login` also signs you in here, and signing out here also signs out those tools.

## Appearance

The **Appearance** section controls how the app looks:

- **Theme** â€” switch between **Light**, **Dark**, or **System**. Teklrn Desktop starts in **Dark** until you choose a theme.
- **Color theme** â€” choose the app's color theme from the dropdown, such as **Teklrn**.
- **Accent color** â€” use the theme's accent (the **Theme** option) or pick your own from the color swatches.
- **Sidebar vibrancy** â€” toggle a translucent sidebar background on or off.
- **Interface text size** â€” adjust the text size in the sidebar, menus, and settings.
- **Chat text size** â€” adjust the text size of chat messages, the input, and tool output.

## Notifications

The **Notifications** section controls when Teklrn plays a sound to get your attention. While Teklrn is in the background, it also shows a system notification. Set each of these:

- **When Teklrn finishes** â€” Teklrn completed its turn, including any background subagents.
- **When Teklrn needs you** â€” an approval, a question, or an error. Requests answered by **Automatically approve** don't play a sound.

For each, choose **Never**, **When I'm not looking** (skips the session you have open), or **Always**. Select the speaker button to preview the sound. To silence the system notifications entirely, use your operating system's notification settings.

## Conda Environments

Create and manage conda environments and their packages. See [Conda environments](/docs/desktop/features/environments) for what you can do here. Requires a Teklrn account.

## Notebooks

The **Notebooks** section has two settings:

- **Automatically create environment.yml** â€” give new notebooks a shared conda environment in their workspace.
- **Trust new notebooks** â€” skip the dependency approval prompt for new notebooks.

See [Notebooks](/docs/desktop/features/notebooks) for working with notebooks in a chat. Requires a Teklrn account; if you're signed out, the section shows a **Sign in to Teklrn** prompt, the same as Conda Environments.

## Privacy

The **Privacy** section has a single **Share usage analytics and crash reports** toggle, enabled by default. Product telemetry and crash reports help us understand feature usage and diagnose problems. Turn the toggle off to disable sharing, including telemetry from the embedded Teklrn service and conda environment manager. Desktop's preference takes precedence over standalone CLI telemetry settings.

See [Desktop product telemetry controls](/docs/getting-started/settings/product-telemetry#teklrn-desktop) for how the preference reaches running services and when to restart Desktop to ensure all embedded services use the saved choice.

It also explains data handling for **free models**: because they may route your requests to providers that log prompts and outputs, don't submit personal or confidential data when using them. See [Using Teklrn for Free](/docs/getting-started/using-teklrn-for-free) for details, and use the chat model picker's filter to exclude free models.

## Shortcuts

The **Shortcuts** section lets you see, change, or turn off the app's keyboard shortcuts.

- **Tabs** and **Sessions** include numbered shortcuts: **Go to tab 1**â€“**8** (âŒ˜1â€“8 on macOS, Ctrl+1â€“8 on Windows/Linux) and **Go to last tab** (âŒ˜9 / Ctrl+9); **Go to session 1**â€“**8** (âŒƒ1â€“8 on macOS, Alt+1â€“8 on Windows/Linux) and **Go to last session** (âŒƒ9 / Alt+9). Change or turn off each one like any other shortcut.
- **All shortcuts** â€” select a shortcut and press the new keys to change it (Esc cancels). Hover a shortcut and select Ã— to turn it off. A new shortcut must include âŒ˜, âŒƒ, or âŒ¥ (Ctrl or Alt on Windows/Linux). Teklrn tells you if a shortcut is reserved by the system or already used by another action. Select â†º next to a changed shortcut to restore its default. Shortcuts you can't change, like Enter to send, are in the **full list**.
- **Reset all** restores every default.

Press âŒ˜/ (macOS) or Ctrl+/ (Windows/Linux) anywhere to open the searchable **Keyboard shortcuts** reference.
