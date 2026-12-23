# ChaosGate plugins by edelarrow

Plugins for .hack//Epitaph (formerly Re-Fragment), for [ChaosGate](https://github.com/dotChaosGate/ChaosGate).

| Plugin | Where to get it in ChaosGate |
|---|---|
| **No Camera Shake** | It's an official plugin: open All plugins and press Install. Nothing to add. |
| **No Screen Flash** | Add the address below, then install it from All plugins. |
| **Buff Timers** | Add the address below, then install it from All plugins. |
| **MoveAnything** | Add the address below, then install it from All plugins. |

## Add this list to ChaosGate

You need ChaosGate 0.8.33 or later.

1. Start the game through ChaosGate and press Insert.
2. Open Settings, General, Sources. Under Third-party repositories, paste this address and press Add:

   ```
   https://raw.githubusercontent.com/edelarrow/ChaosGate-Plugins/main/manifest.json
   ```

3. Open All plugins. The plugins from this list have a THIRD-PARTY badge. Install the ones you want.

Leave "Official plugins from GitHub" ticked on the same page. ChaosGate needs its own list before it shows any others.

ChaosGate doesn't check plugins from third-party repositories; that's what the badge says. New versions are announced in
ChaosGate, never installed without you.

If you installed one of these plugins from the `plugins-available` folder, ChaosGate won't update that copy from here.
Uninstall it first, leaving "Delete its settings too" unticked so your settings stay, then install it from this list.

## Plugins in this list

<!-- plugins: written by Publish-PluginRepo.ps1 -->
| Plugin | Version | What it does | Game versions |
|---|---|---|---|
| No Screen Flash | 1.4.0 | Stops the negative-colour flashes, static and double image when you die and at the boss door, the TV switch-off when you die, the double image and white or yellow screen flashes in fights, and the lightning in stormy fields. | v0.1.825a |
| Buff Timers | 0.3.3 | Shows how many seconds are left on each buff, in place of the bar under its icon, for you and your party. | v0.1.825a |
| MoveAnything | 1.1.0 | Move the whole HUD and chat: drag parts where you want them, resize or hide them, snap or center them, and choose which way the party's panels go, with their buffs beside them if you like. Everything you move stays on screen. F8 starts editing. Was HUD Layout. | v0.1.753a, v0.1.758a, v0.1.825a |
<!-- /plugins -->

**No Screen Flash** has a box for each effect in its settings. All are on at first. From 1.4.0 it also stops the lightning
in stormy fields; the rain and the thunder's sound stay.

**Buff Timers** needs the game's own "Buff Timers" option to be on. The server never sends the seconds, so the plugin
works them out from how fast each bar falls. The first time it sees a buff, the bar stays until the plugin knows; after
that, the number is there from the start. Debuffs have no timer, because the server sends nothing for them. It keeps a
log of the buffs it measured, `buff-log.txt`, in its settings folder on your PC; party members are only numbered in it.
It also works with ChaosGate's Custom HUD (0.15 to 0.17), with the numbers on its buff icons. From 0.3.3, unticking
"Keep the bars under them" hides Custom HUD's own bars too.

**MoveAnything** changes nothing until you move something. Drag a part of the HUD with the mouse, or press F8 to edit
everything on screen. Don't use it together with ChaosGate's Custom HUD, which replaces the game's HUD, or with the older
HUD Layout and Move Chat, which it replaces. It takes over HUD Layout's settings.

## What's in this repository

- `manifest.json`: the list ChaosGate reads.
- `plugins/`: the plugin zips the list points to. Only the newest version of each plugin is here; a new
  version gets a new zip, and the old one is removed.
- `No-Camera-Shake/`: No Camera Shake's source and build.
