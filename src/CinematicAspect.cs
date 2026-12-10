using System;
using Modding;
using UnityEngine;
using UnityEngine.Video;

namespace CinematicAspect
{
    // Cause: the game's EmbeddedCinematicVideoPlayer renders the 1920x1080 video into a texture the size of the
    // screen (e.g. 5120x1440 on 32:9) with aspectRatio = FitHorizontally, then that texture is mapped onto a 16:9 quad.
    // On any non-16:9 screen the video gets scaled to the texture width, cropped vertically, then squeezed horizontally.
    // With Stretch the video fills the texture and the 16:9 quad restores the correct aspect ratio.
    public class CinematicAspect : Mod
    {
        internal static CinematicAspect Instance;

        public CinematicAspect() : base("Cinematic Aspect") { }

        public override string GetVersion() { return "1.0.0.0"; }

        public override void Initialize()
        {
            Instance = this;
            On.CinematicVideoPlayer.Create += OnCreate;
#if TEST
            GameObject t = new GameObject("CinematicAspectTest");
            UnityEngine.Object.DontDestroyOnLoad(t);
            t.AddComponent<TestKey>();
#endif
        }

        private static CinematicVideoPlayer OnCreate(On.CinematicVideoPlayer.orig_Create orig, CinematicVideoPlayerConfig config)
        {
            CinematicVideoPlayer p = orig(config);
            try
            {
                if (config != null && config.MeshRenderer != null)
                {
                    GameObject go = config.MeshRenderer.gameObject;
                    if (go.GetComponent<AspectFixer>() == null) go.AddComponent<AspectFixer>();
                }
            }
            catch (Exception e) { Instance.LogError(e.ToString()); }
            return p;
        }
    }

    public class AspectFixer : MonoBehaviour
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
            bool nofix = System.IO.File.Exists(System.IO.Path.Combine(Application.persistentDataPath, "cinematic_test_nofix"));
            if (vp.isPlaying && vp.time >= nextShot)
            {
                string dir = System.IO.Path.Combine(Application.persistentDataPath, "cinematic_shots");
                System.IO.Directory.CreateDirectory(dir);
                string f = System.IO.Path.Combine(dir, gameObject.scene.name + "_" + (nofix ? "before" : "after") + "_" + ((int)nextShot).ToString("000") + ".png");
                ScreenCapture.CaptureScreenshot(f);
                nextShot += 3f;
                Renderer r = GetComponent<Renderer>();
                Camera cam = Camera.main;
                foreach (Camera c in Camera.allCameras) if ((c.cullingMask & (1 << gameObject.layer)) != 0 && (cam == null || c.depth > cam.depth)) cam = c;
                Bounds b = r.bounds;
                Vector3 p0 = cam.WorldToScreenPoint(b.min), p1 = cam.WorldToScreenPoint(b.max);
                Texture tex = r.material.mainTexture;
                CinematicAspect.Instance.Log("TEST t=" + vp.time.ToString("F1") + " quad on screen " + Mathf.Abs(p1.x - p0.x).ToString("F0") + "x" + Mathf.Abs(p1.y - p0.y).ToString("F0")
                    + " tex " + (tex != null ? tex.width + "x" + tex.height : "null") + " screen " + Screen.width + "x" + Screen.height
                    + " cam '" + cam.name + "' aspect " + cam.aspect.ToString("F3") + " rect " + cam.pixelRect + " lossyScale " + transform.lossyScale + " video " + vp.width + "x" + vp.height + " mode " + vp.aspectRatio);
            }
            if (nofix) return;
#endif
            if (vp.aspectRatio != VideoAspectRatio.Stretch)
            {
                CinematicAspect.Instance.Log("Video '" + gameObject.name + "' (" + gameObject.scene.name + ") : aspectRatio " + vp.aspectRatio + " -> Stretch");
                vp.aspectRatio = VideoAspectRatio.Stretch;
            }
        }
    }

#if TEST
    public class TestKey : MonoBehaviour
    {
        private bool done;
        private float menuTime = -1f;
        private void Update()
        {
            bool menu = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Menu_Title";
            if (menu && menuTime < 0f) menuTime = Time.realtimeSinceStartup;
            if (!done && menu && menuTime > 0f && Time.realtimeSinceStartup - menuTime > 8f)
            {
                done = true;
                string sc = "Opening_Sequence";
                string f = System.IO.Path.Combine(Application.persistentDataPath, "cinematic_test_scene.txt");
                if (System.IO.File.Exists(f)) sc = System.IO.File.ReadAllText(f).Trim();
                CinematicAspect.Instance.Log("TEST: loading " + sc);
                UnityEngine.SceneManagement.SceneManager.LoadScene(sc);
            }
        }
    }
#endif
}
