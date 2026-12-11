# RecRoomDec2020Patch

A BepInEx plugin for the December 2020 Rec Room build. It redirects the client from
the official name server to a custom one and disables the client-side anti-cheat that
otherwise kicks the session a few seconds after joining a room.

Not affiliated with Against Gravity / Rec Room. No game files are included.

## What it patches

| File | What it does |
| --- | --- |
| `Patches/Manager.cs` | Disables `EACManager`, `CheatManager`, `HileManager` and the Anti-Cheat Toolkit `InjectionDetector`, so the client never scans for or reports the injected assembly. |
| `Patches/Images.cs` | Skips the `Content-Signature` RSA check on downloaded images, so pictures served by your own server load without Rec Room's signing key. |
| `Patches/NameServerRedirect.cs` | Rewrites every request to `ns.rec.net` so it goes to your name server instead. |
| `Patches/PhotonPatches.cs` | Forces the Photon realtime/voice app ids, name-server lookup and region used for matchmaking. |
| `Plugin.cs` | BepInEx entry point (`com.randomserver.dec2020`). Defines `Plugin.Log`. |

## Requirements

- Rec Room, December 2020 build (IL2CPP)
- [BepInEx 6](https://builds.bepinex.dev/projects/bepinex_be) IL2CPP installed in that build
- .NET 9 SDK, only if you want to compile it yourself

## You need your own Photon AppId

`Patches/PhotonPatches.cs` ships with placeholders:

```csharp
public const string AppIdRealtime = "PLEASE CHANGE THIS";
public const string AppIdVoice = "PLEASE CHANGE THIS";
```

Create a free app at [dashboard.photonengine.com](https://dashboard.photonengine.com), copy
its Realtime and Voice app ids into those two lines, then rebuild. Without that the game
loads fine but cannot join or host rooms.

## Build

`GamePath` must point at the folder that contains `RecRoom.exe` and `BepInEx`:

```powershell
dotnet build -p:GamePath="C:\path\to\RecRoom\2020"
```

Output: `RecRoomDec2020Patch\bin\Debug\net9.0\RecRoomDec2020Patch.dll` — that is the only
file you need. The build does not copy any of the game's assemblies into `bin`, so the
output folder stays a single DLL (plus a `.pdb` if you want readable stack traces).

(`GamePath` defaults to a placeholder, so building without the property fails with a
message telling you to set it.)

## Install

Drag and drop `RecRoomDec2020Patch.dll` into `<game folder>\BepInEx\plugins\` and start
the game.
BepInEx logs to `<game folder>\BepInEx\LogOutput.log`; look for `Patch Loaded`.
The Build that was used for the making of this patch was 20201210.

## Point it at your server

Edit these two values in `Patches/NameServerRedirect.cs` and rebuild:

```csharp
public const string YourNameServerURL = "http://localhost:2059";
public static bool LogAllRequests = false;
```

- The URL must answer the name-server request at both `/` and `/2/` with the service
  URLs JSON (`Auth`, `API`, `WWW`, `Notifications`, `Images`, `CDN`, `Commerce`,
  `Matchmaking`, `Storage`, ...).
- Set `LogAllRequests = true` to log every HTTP request the client makes, including
  the ones already pointing at your server. Useful while filling in missing endpoints.

## Notes

- Developed and tested against RebornRec as a private test server. RebornRec does not
  implement every API the 2020 client expects, so some features stay broken there; a
  server you control is the intended setup.
- The 2020 client hard-codes a fixed set of endpoints. Missing ones break individual
  features (store, clubs, rewards) but do not stop login or room joins.
- Disabling the anti-cheat only affects your own client. It does not unlock anything
  server-side, and it is not a substitute for a server that ignores the reports.

## Credit

You do not need to credit me. Use it, fork it, copy it into your own mod pack, rename
it, ship it — no attribution required and no permission needed. That is what the
[LICENSE](LICENSE) (The Unlicense) says in legal terms.

---

*this readme was made by AI... im too lazy to make a README 😭*
