---
title: "Troubleshooting"
description: "Fixes for common Teklrn Desktop issues, including the local server, git, workspaces, and local models."
---

# Troubleshooting

If something isn't working in Teklrn Desktop, start here.

## The app can't reach the agent

Teklrn Desktop runs the agent through a local server (a `kilo serve` process) that starts when the app opens. If chats fail to respond:

- Wait a moment after launch â€” the server needs to report healthy before it accepts requests. If the server stops, Teklrn Desktop tries to restart it automatically.
- Make sure you're signed in to your [Teklrn account](/docs/desktop/settings/ai#ai-providers) so hosted models are available.
- If you see **Teklrn isn't running**, select **Restart**. Restarting the app also relaunches the server.

## The Changes tab or branch picker isn't available

Git integration needs your system `git`. If the tools are missing or not working:

- Confirm `git` is installed and on your `PATH`. 
- If you see *Teklrn Desktop needs Git 2.17 or newer, but found Git â€¦*, your `git` is too old. Update Git (run `git --version` to check), then restart Teklrn Desktop.
- If the folder isn't a git repository, use **Initialize Git** in the Changes tab to create one. See [Git integration](/docs/desktop/features/git#set-up-git-for-a-folder).
- For bare or unsafe repositories, the **Use** and **Branch** fields on the New Session page are intentionally hidden.
- **macOS:** if git reports that you haven't agreed to the Xcode license, run `sudo xcodebuild -license` in Terminal, accept it, then try again.
- **macOS:** if you see *Git was not found. Install Git, then restart Teklrn Desktop.*, the Xcode Command Line Tools may be missing. Run `xcode-select --install` in Terminal, then restart Teklrn Desktop.

## A workspace shows a warning icon

One or more of the workspace's folders can't be found â€” it was moved, renamed, deleted, or is on a drive that isn't connected. Select the warning icon to open **Edit workspace**. Use **Add folder** to choose the folder's new location and remove the old entry with **Ã—**. If the folder you removed was **Primary**, the first remaining folder becomes primary, so select **Make primary** on the right folder if needed. Then select **Save**.

## The agent asks you to sign in

Conda environments and notebooks require a Teklrn account. When the agent needs one of these while you're signed out, it shows a sign-in card in the chat. If you select **Not now**, the agent stops using that feature's tools until you sign in or restart the app. Declining one feature doesn't affect the others.

## A local model isn't listed in a chat

Local models appear in the model picker only after the **Local Model Server** is enabled and you've added a model. Check the [Local Model Server](/docs/desktop/settings/ai#local-model-server) settings.

## The agent can't find a file in a gitignored folder

When the agent searches your workspace for files, it skips anything excluded by your `.gitignore`. If a notebook or other file lives in an ignored folder, the agent won't find it by searching â€” but it can still open and edit the file once you point it there:

- **Open it from the [Files](/docs/desktop/features/files) tab.** The Files tab shows gitignored files and folders, so you can browse to the file and open it directly.
- **Mention it with `@`** in the chat and select the file from the list.
- **Give the agent the path**, for example: "Open `data/scratch/analysis.ipynb`."
