using System.Collections;
using UnityEngine;

namespace AspectRatioFixes
{
    // Unity keeps the last resolution in the registry and reuses it on the next launch, even on another display.
    // Going from a 32:9 monitor (5120x1440) to a 4K TV gives 3840x1440 stretched to 3840x2160, and the other way
    // round gives a 16:9 image with big black bars. At startup, when the game is fullscreen and the resolutions
    // don't match, this switches the game to the native resolution of the display it runs on.
    internal static class ResolutionFix
    {
        internal static void RunAtStartup()
        {
            GameObject go = new GameObject("AspectRatioFixes.ResolutionFix");
            Object.DontDestroyOnLoad(go);
            go.AddComponent<ResolutionChecker>();
        }
    }

    public class ResolutionChecker : MonoBehaviour
    {
        private IEnumerator Start()
        {
            // Let the first frames render so Screen reports the real values.
            yield return null;
            yield return null;
            if (Check())
            {
                yield return new WaitForSecondsRealtime(1f);
                AspectRatioFixes.Instance.Log($"Now at {Screen.width}x{Screen.height} ({Screen.fullScreenMode})");
            }
            Destroy(gameObject);
        }

        // Returns true if the resolution was changed.
        private static bool Check()
        {
            FullScreenMode mode = Screen.fullScreenMode;
            int w = Screen.width, h = Screen.height;
            int nativeW, nativeH;
            string source;
            if (WindowsMonitor.TryGetGameMonitorSize(out nativeW, out nativeH))
                source = "monitor of the game window";
            else
            {
                nativeW = Display.main.systemWidth;
                nativeH = Display.main.systemHeight;
                source = "Unity main display";
            }
            AspectRatioFixes.Instance.Log($"Native resolution from {source}: {nativeW}x{nativeH}");

            if (mode == FullScreenMode.Windowed)
            {
                AspectRatioFixes.Instance.Log($"Windowed mode ({w}x{h}): resolution left unchanged");
                return false;
            }
            if (nativeW <= 0 || nativeH <= 0)
            {
                AspectRatioFixes.Instance.LogWarn($"Native resolution unknown ({nativeW}x{nativeH}), keeping {w}x{h}");
                return false;
            }
            if (!AspectRatioFixes.GS.FixResolution)
            {
                AspectRatioFixes.Instance.Log($"Native resolution fix disabled: game started at {w}x{h} ({mode}), display is {nativeW}x{nativeH}");
                return false;
            }
            if (w == nativeW && h == nativeH)
            {
                AspectRatioFixes.Instance.Log($"Already at the display's native resolution {w}x{h} ({mode})");
                return false;
            }

            AspectRatioFixes.Instance.Log($"Game at {w}x{h} but the display is {nativeW}x{nativeH}: switching to {nativeW}x{nativeH} ({mode})");
            Screen.SetResolution(nativeW, nativeH, mode);
            return true;
        }
    }
}
