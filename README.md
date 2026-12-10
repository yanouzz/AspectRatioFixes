# Cinematic Aspect

A Hollow Knight mod that fixes squashed video cinematics (intro, endings, etc.) on screens that are not 16:9.

Made to be used with [WideCamera](https://github.com/SFGrenade/WideCamera) on ultrawide screens (21:9, 32:9, 48:9...). It is installed automatically as a dependency.

## Before / after

Screenshots from the intro cinematic, on a 32:9 screen (5120x1440). Same moment of the video in each pair.

The Black Egg:

![Before / after - Black Egg](docs/black_egg.jpg)

The Knight arriving at Dirtmouth:

![Before / after - the Knight](docs/knight.jpg)

## The problem

The game renders the 1920x1080 cutscene video into a texture the size of your screen, with Unity's
`VideoAspectRatio.FitHorizontally`, then shows that texture on a 16:9 quad. On a non-16:9 screen, the video
is scaled to the screen width, cropped at the top and bottom, then squeezed back horizontally onto the 16:9 quad.
The result: the cinematic looks zoomed in and squashed horizontally.

This happens in the base game too, but most players only notice it with WideCamera on an ultrawide screen.

## The fix

Cinematic Aspect sets the video player to `VideoAspectRatio.Stretch`. The video fills the screen-sized texture,
and the 16:9 quad brings it back to its real aspect ratio. Cinematics display in 16:9, undistorted, with black bars
on the sides.

The fix depends on the aspect ratio, not the resolution, so 720p, 1080p, 1440p, 4K and 5K all work the same way.

Tested on the intro (same video frame compared with a native 16:9 screen): 16:10, 21:9 (3440x1440), 32:9 (5120x1440)
and 48:9 (3840x720), with WideCamera, and 21:9 without WideCamera.

## Installation

Install it with [Lumafly](https://themulhima.github.io/Lumafly/) (search for "Cinematic Aspect"). WideCamera is installed with it.

Manual install: put `CinematicAspect.dll` in `hollow_knight_Data/Managed/Mods/CinematicAspect/`.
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
- `bin/Release/CinematicAspect.dll`
- `bin/Publish/CinematicAspect.zip` (release package) and `bin/Publish/SHA256.txt`

Add `-p:CopyToGame=true` to copy the DLL into the game's `Mods/CinematicAspect/` folder after building.

## Credits

Made with Claude Code (AI-assisted).
