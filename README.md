# Aspect Ratio Fixes

A Hollow Knight mod with two fixes for ultrawide screens and for players who switch between displays:

- **Cinematics**: video cutscenes (intro, endings...) are shown in 16:9 without distortion on screens that are not 16:9.
- **Native resolution at startup**: the game switches to the native resolution of the display it runs on, so moving
  between displays no longer gives a stretched image or black bars.

Each fix can be turned on or off in **Options > Mods > Aspect Ratio Fixes**.

Made to be used with [WideCamera](https://github.com/SFGrenade/WideCamera) on ultrawide screens (21:9, 32:9, 48:9...).
It is installed automatically as a dependency.

Formerly named **Cinematic Aspect**.

## Cinematics: before / after

Screenshots from the intro cinematic, on a 32:9 screen (5120x1440). Same moment of the video in each pair.

The Black Egg:

![Before / after - Black Egg](docs/black_egg.jpg)

The Knight arriving at Dirtmouth:

![Before / after - the Knight](docs/knight.jpg)

## Cinematics: the problem

The game renders the 1920x1080 cutscene video into a texture the size of your screen, with Unity's
`VideoAspectRatio.FitHorizontally`, then shows that texture on a 16:9 quad. On a non-16:9 screen, the video
is scaled to the screen width, cropped at the top and bottom, then squeezed back horizontally onto the 16:9 quad.
The result: the cinematic looks zoomed in and squashed horizontally.

This happens in the base game too, but most players only notice it with WideCamera on an ultrawide screen.

## Cinematics: the fix

The mod sets the video player to `VideoAspectRatio.Stretch`. The video fills the screen-sized texture,
and the 16:9 quad brings it back to its real aspect ratio. Cinematics display in 16:9, undistorted, with black bars
on the sides.

The fix depends on the aspect ratio, not the resolution, so 720p, 1080p, 1440p, 4K and 5K all work the same way.

Tested on the intro (same video frame compared with a native 16:9 screen): 16:10, 21:9 (3440x1440), 32:9 (5120x1440)
and 48:9 (3840x720), with WideCamera, and 21:9 without WideCamera.

## Native resolution at startup

Unity saves the last resolution and reuses it on the next launch, even if you are now on another display.
When the saved resolution doesn't fit the new display, it is only shrunk to fit, not replaced by the native one:

- after playing on a 4K TV (3840x2160), a 32:9 monitor (5120x1440) gets 3840x1440: a narrower image with black bars
  on the sides (tested);
- after playing on a 1440p 16:9 screen (2560x1440), a 32:9 monitor keeps 2560x1440: a 16:9 image with big black bars;
- a resolution forced with Steam launch options (`-screen-width` / `-screen-height`) has the same effect: a
  5120x1440 launch option on a 4K TV gives 3840x1440 stretched to the whole screen (tested).

The usual workaround is to change the resolution in the options each time, or to delete the game's registry key
(which also resets volume, brightness and key bindings).

At startup, when the game is fullscreen, the mod compares the game's resolution with the native resolution of the
current display and switches to the native one if they differ. In windowed mode it does nothing. Your settings and
the registry are left untouched.

## Installation

Install it with [Lumafly](https://themulhima.github.io/Lumafly/) (search for "Aspect Ratio Fixes"). WideCamera is installed with it.

Manual install: put `AspectRatioFixes.dll` in `hollow_knight_Data/Managed/Mods/AspectRatioFixes/`.
Requires the Modding API.

## Building

Requires the [.NET SDK](https://dotnet.microsoft.com/download) and Hollow Knight with the Modding API installed.

```
dotnet build -c Release
```

The project references the game's `Managed` folder through the `HollowKnightRefs` property. It defaults to the
Steam install path; if your game is elsewhere, either pass it on the command line:

```
dotnet build -c Release -p:HollowKnightRefs="D:/Games/Hollow Knight/hollow_knight_Data/Managed"
```

or create a `LocalOverrides.targets` file next to the `.csproj` (ignored by git):

```xml
<Project>
  <PropertyGroup>
    <HollowKnightRefs>D:/Games/Hollow Knight/hollow_knight_Data/Managed</HollowKnightRefs>
  </PropertyGroup>
</Project>
```

Outputs:
- `bin/Release/AspectRatioFixes.dll`
- `bin/Publish/AspectRatioFixes.zip` (release package) and `bin/Publish/SHA256.txt`

Add `-p:CopyToGame=true` to copy the DLL into the game's `Mods/AspectRatioFixes/` folder after building.
