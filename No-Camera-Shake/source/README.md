# No Camera Shake

A [ChaosGate](https://github.com/dotChaosGate/ChaosGate) plugin for Epitaph (formerly Re-Fragment) that stops the
camera from shaking.

Its settings have one box, "Turn off camera shake", which is ticked at first. Untick it to have the shakes back.

## How it works

All camera shakes go through one game function, which queues them. The plugin finds that function by its bytes and
changes one 5-byte instruction in it, in memory, with `GameMemory.PatchCode`. The function then always takes its own
"the queue has no room" exit, so nothing is queued and nothing shakes. No caller reads its result.

- No game file changes.
- The original bytes go back when the box is unticked or the plugin is unloaded.
- If a game update changes that function, the plugin leaves the game alone and says so.

It needs ChaosGate 0.8.4 or later (API level 9). It was tested offline on clients 0.1.705a, 0.1.720a and 0.1.758a.

## Install

1. Download `NoCameraShake-<version>.zip` from this repository's [Releases](../../releases) page. The "Source code"
   downloads there are the code, not the plugin.
2. Copy the zip's `NoCameraShake` folder into the `plugins-available` folder of your ChaosGate install, so that you have
   `plugins-available\NoCameraShake\NoCameraShake.dll` and `plugin.json`.
3. In ChaosGate, open All plugins and install No Camera Shake. It shows an UNVERIFIED badge, because it does not come
   from ChaosGate's signed plugin list.

The zip also has a `source` folder, the code its DLL was built from, and `VERIFY.txt`, which gives the files' SHA-256
and how to rebuild the DLL and check that it comes out the same. ChaosGate needs neither.

If No Camera Shake is in ChaosGate's official plugins, install it from there instead: that copy is signed, and
ChaosGate offers its updates.

## Build

```
dotnet build NoCameraShake -c Release
```

The plugin is then in `NoCameraShake\bin\Release\net8.0-windows`. It needs the .NET 8 SDK and ChaosGate's framework,
taken from the first of:

- `-p:ChaosGateFramework=<full path of ChaosGate.Framework.dll>`, such as the one in a ChaosGate install's `framework`
  folder;
- `-p:ChaosGateRepo=<clone>`, a clone of [ChaosGate](https://github.com/dotChaosGate/ChaosGate);
- a ChaosGate clone next to this repository;
- a ChaosGate clone in `Documents\GitHub\ChaosGate`.

`-p:ChaosGateData=<ChaosGate>\data` also copies the plugin into ChaosGate, which reloads it in the running game.
