using System;
using System.Reflection;
using System.Runtime.InteropServices;
using BepInEx;
using HarmonyLib;
using UnityEngine;

namespace RoR2ClearBars;

[BepInPlugin(Id, "RoR2 Clear Bars", "1.0.0")]
[BepInProcess("Risk of Rain 2.exe")]
public sealed class Plugin : BaseUnityPlugin
{
    private const string Id = "io.github.kolpaa.ror2clearbars";
    private Harmony patches;
    private static Plugin instance;
    private static Type imageType;
    private static PropertyInfo material;
    private static bool reported;

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Unicode)]
    private static extern IntPtr GetModuleHandleW(string module);

    [DllImport("kernel32.dll", ExactSpelling = true, CharSet = CharSet.Ansi)]
    private static extern IntPtr GetProcAddress(IntPtr module, string symbol);

    private void Awake()
    {
        if (Application.platform != RuntimePlatform.WindowsPlayer) return;
        var nt = GetModuleHandleW("ntdll.dll");
        if (nt == IntPtr.Zero || GetProcAddress(nt, "wine_get_version") == IntPtr.Zero) return;

        try
        {
            // Resolve the game's own components. No game or uGUI assemblies ship with this mod.
            var bar = Type.GetType("RoR2.UI.HealthBar, RoR2");
            var start = bar?.GetMethod("Start", BindingFlags.Instance | BindingFlags.NonPublic |
                BindingFlags.Public, null, Type.EmptyTypes, null);
            imageType = Type.GetType("UnityEngine.UI.Image, UnityEngine.UI");
            material = imageType?.GetProperty("material");
            if (start == null || bar.GetField("barContainer")?.FieldType != typeof(RectTransform) ||
                material?.PropertyType != typeof(Material) || !material.CanRead || !material.CanWrite)
            {
                Logger.LogWarning("Unrecognized health bar API. Leaving the UI unchanged.");
                return;
            }

            patches = new Harmony(Id);
            patches.Patch(start, prefix: new HarmonyMethod(typeof(Plugin), nameof(Prepare)));
            instance = this;
            Logger.LogInfo("Watching overhead combat bars under Wine.");
        }
        catch (Exception error)
        {
            Logger.LogError($"Could not enable combat bar correction. {error}");
        }
    }

    private void OnDestroy()
    {
        instance = null;
        patches?.UnpatchSelf();
    }

    // Install once, before the game allocates its first fill image.
    internal static void Prepare(Component __instance, RectTransform ___barContainer)
    {
        if (!instance || !__instance || !___barContainer) return;
        if (__instance.name != "CombatHealthbar(Clone)") return;
        if (!___barContainer.GetComponent<SegmentWatcher>())
            ___barContainer.gameObject.AddComponent<SegmentWatcher>();
    }

    internal static void UpdateSegments(Transform container)
    {
        if (!instance || !container) return;
        try
        {
            for (int i = 0; i < container.childCount; i++)
            {
                var image = container.GetChild(i).GetComponent(imageType);
                if (!image) continue;
                var current = material.GetValue(image) as Material;
                if (!current || !current.shader || current.shader.name != "UI/Healthbar" ||
                    current.name != "matHealthSubBar") continue;

                // Null asks uGUI for its standard material, including mask handling.
                // Keep the game's sprite, tint, rect, damage trail and shield layers.
                material.SetValue(image, null);
                if (!reported)
                {
                    instance.Logger.LogInfo($"First combat fill restored at frame {Time.frameCount}.");
                    reported = true;
                }
            }
        }
        catch (Exception error)
        {
            instance.Logger.LogWarning($"Stopped processing bar images. {error.Message}");
            instance = null;
        }
    }
}
