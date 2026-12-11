using System.Collections.Generic;
using Modding;
using UnityEngine;

namespace AspectRatioFixes
{
    public class Settings
    {
        public bool FixCinematics = true;
        public bool FixResolution = true;
    }

    public class AspectRatioFixes : Mod, IGlobalSettings<Settings>, IMenuMod
    {
        internal static AspectRatioFixes Instance;
        internal static Settings GS = new Settings();

        public AspectRatioFixes() : base("Aspect Ratio Fixes") { }

        public override string GetVersion() => "1.1.0.0";

        public override void Initialize()
        {
            Instance = this;
            CinematicFix.Hook();
            ResolutionFix.RunAtStartup();
#if TEST
            GameObject t = new GameObject("AspectRatioFixesTest");
            Object.DontDestroyOnLoad(t);
            t.AddComponent<TestLoader>();
#endif
        }

        public void OnLoadGlobal(Settings s) => GS = s ?? new Settings();
        public Settings OnSaveGlobal() => GS;

        public bool ToggleButtonInsideMenu => false;

        public List<IMenuMod.MenuEntry> GetMenuData(IMenuMod.MenuEntry? toggleButtonEntry)
        {
            string[] onOff = { "Off", "On" };
            return new List<IMenuMod.MenuEntry>
            {
                new IMenuMod.MenuEntry("Fix cinematics", onOff,
                    "Show video cutscenes in 16:9 without distortion on non-16:9 screens",
                    i => GS.FixCinematics = i == 1, () => GS.FixCinematics ? 1 : 0),
                new IMenuMod.MenuEntry("Native resolution at startup", onOff,
                    "Switch to the display's native resolution when the game starts (takes effect on next launch)",
                    i => GS.FixResolution = i == 1, () => GS.FixResolution ? 1 : 0),
            };
        }
    }

#if TEST
    // Test build only (dotnet build -p:DefineConstants=TEST): loads a cinematic scene from the title menu.
    public class TestLoader : MonoBehaviour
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
                AspectRatioFixes.Instance.Log("TEST: loading " + sc);
                UnityEngine.SceneManagement.SceneManager.LoadScene(sc);
            }
        }
    }
#endif
}
