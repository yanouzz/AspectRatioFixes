using System;
using UnityEngine;
using UnityEngine.Video;

namespace AspectRatioFixes
{
    // The game's EmbeddedCinematicVideoPlayer renders the 1920x1080 video into a texture the size of the screen
    // (e.g. 5120x1440 on 32:9) with aspectRatio = FitHorizontally, then that texture is mapped onto a 16:9 quad.
    // On any non-16:9 screen the video gets scaled to the texture width, cropped vertically, then squeezed horizontally.
    // With Stretch the video fills the texture and the 16:9 quad restores the correct aspect ratio.
    internal static class CinematicFix
    {
        internal static void Hook() => On.CinematicVideoPlayer.Create += OnCreate;

        private static CinematicVideoPlayer OnCreate(On.CinematicVideoPlayer.orig_Create orig, CinematicVideoPlayerConfig config)
        {
            CinematicVideoPlayer p = orig(config);
            try
            {
                if (config != null && config.MeshRenderer != null)
                {
                    GameObject go = config.MeshRenderer.gameObject;
                    if (go.GetComponent<CinematicAspectFixer>() == null) go.AddComponent<CinematicAspectFixer>();
                }
            }
            catch (Exception e) { AspectRatioFixes.Instance.LogError(e.ToString()); }
            return p;
        }
    }

    public class CinematicAspectFixer : MonoBehaviour
    {
        private VideoPlayer vp;
#if TEST
        private float nextShot = 1f;
#endif

        private void LateUpdate()
        {
            if (vp == null) vp = GetComponent<VideoPlayer>();
            if (vp == null) return;
#if TEST
            if (vp.isPlaying && vp.time >= nextShot)
            {
                string dir = System.IO.Path.Combine(Application.persistentDataPath, "cinematic_shots");
                System.IO.Directory.CreateDirectory(dir);
                string tag = AspectRatioFixes.GS.FixCinematics ? "after" : "before";
                ScreenCapture.CaptureScreenshot(System.IO.Path.Combine(dir, gameObject.scene.name + "_" + tag + "_" + ((int)nextShot).ToString("000") + ".png"));
                nextShot += 3f;
                Texture tex = GetComponent<Renderer>().material.mainTexture;
                AspectRatioFixes.Instance.Log("TEST t=" + vp.time.ToString("F1") + " tex " + (tex != null ? tex.width + "x" + tex.height : "null")
                    + " screen " + Screen.width + "x" + Screen.height + " video " + vp.width + "x" + vp.height + " mode " + vp.aspectRatio);
            }
#endif
            if (!AspectRatioFixes.GS.FixCinematics) return;
            if (vp.aspectRatio != VideoAspectRatio.Stretch)
            {
                AspectRatioFixes.Instance.Log("Video '" + gameObject.name + "' (" + gameObject.scene.name + "): aspectRatio " + vp.aspectRatio + " -> Stretch");
                vp.aspectRatio = VideoAspectRatio.Stretch;
            }
        }
    }
}
