# Silksong - Animals Bind Mod

A meme mod for Hollow Knight: Silksong.
Whenever the player Binds with the Beast Crest equipped, it plays Maroon 5's "Animals".

## Features
- **No separate audio file required**: A short audio excerpt is embedded in the DLL. Only BepInEx is required.
- **Scaling playback**: The first Bind plays at 1.0x. Each subsequent consecutive Bind adds 0.1x, capped at 2.5x.
- **State Reset**: The multiplier resets when the player dies/respawns, rests at a Bench, or loads a save.
- **Pause Support**: Playback pauses and resumes with the game pause state.

## Installation
1. Install [BepInEx 5.4.x (x64)](https://github.com/BepInEx/BepInEx/releases) to your Silksong game folder.
2. Download the latest `.zip` from the [Releases](https://github.com/XHyair-X/hkss-BindAutoPlayAnimals/releases) page.
3. Extract `SilkSongAnimalsPlugin.dll` into `BepInEx/plugins/`.
4. Enjoy!

## Build from source
Requires .NET SDK and Silksong Modding Templates.
Due to copyright reasons, the audio file is not included in this repository. Users can pull the repository, rename their own audio file to "animals.wav", and build the project to change the playback content.
Tested with .NET SDK 10.0.
`dotnet build`

## Uninstall
Delete `SilkSongAnimalsPlugin.dll` from `BepInEx/plugins/`.

## Disclaimer
This is a fan-made meme mod and is not affiliated with Team Cherry or Maroon 5.
The embedded audio is a short excerpt of a copyrighted recording; all rights belong to their respective owners.
It is included for personal, non-commercial entertainment only.
Please do not re-upload this DLL or extract/reuse the embedded audio.
If you are a rights holder and want it removed, please open an issue.
This mod is provided as-is, without warranty. Use at your own risk.