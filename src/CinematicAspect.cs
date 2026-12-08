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

        public override string GetVersion() { return "1.1.0.0"; }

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
        private bool logged;
#endif

        private void LateUpdate()
        {
            if (vp == null) vp = GetComponent<VideoPlayer>();
            if (vp == null) return;
            if (vp.aspectRatio != VideoAspectRatio.Stretch)
            {
                CinematicAspect.Instance.Log("Video '" + gameObject.name + "' (" + gameObject.scene.name + ") : aspectRatio " + vp.aspectRatio + " -> Stretch");
                vp.aspectRatio = VideoAspectRatio.Stretch;
            }
#if TEST
            if (!logged && vp.frame >= 240)
            {
                logged = true;
                Renderer r = GetComponent<Renderer>();
                Texture tex = r != null ? r.material.mainTexture : null;
                CinematicAspect.Instance.Log("TEST tex " + (tex != null ? tex.width + "x" + tex.height : "null") + " écran " + Screen.width + "x" + Screen.height);
                string f = System.IO.Path.Combine(Application.persistentDataPath, "cinematic_test.png");
                ScreenCapture.CaptureScreenshot(f);
            }
#endif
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
                CinematicAspect.Instance.Log("TEST : chargement de " + sc);
                UnityEngine.SceneManagement.SceneManager.LoadScene(sc);
            }
        }
    }
#endif
}
