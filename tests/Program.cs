using System;
using System.Reflection;
using RoR2ClearBars;
using UnityEngine;

static void Check(bool success, string scenario)
{
    if (!success) throw new Exception(scenario);
    Console.WriteLine("PASS  " + scenario);
}

static void Send(Component target, string message) =>
    target.GetType().GetMethod(message, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, null);

static void Bind(string name, object value) =>
    typeof(Plugin).GetField(name, BindingFlags.NonPublic | BindingFlags.Static).SetValue(null, value);

static Image Add(Transform parent, Material material)
{
    var child = new RectTransform();
    var image = new Image(material) { transform = child };
    child.gameObject.Components.Add(image);
    parent.Children.Add(child);
    return image;
}

var plugin = new Plugin();
var combat = new Component { name = "CombatHealthbar(Clone)" };
var root = new RectTransform();
Send(plugin, "Awake");
Plugin.Prepare(combat, root);
Check(root.gameObject.Components.Count == 0, "Unsupported runtime stays inactive");

// Simulate successful runtime discovery, then exercise the actual prefix and both Unity callbacks.
Bind("imageType", typeof(Image));
Bind("material", typeof(Image).GetProperty("material"));
Bind("instance", plugin);
foreach (var name in new[] { "HUDHealthBar(Clone)", "CombatHealthbar", "CombatHealthbar(Clone)Extra" })
    Plugin.Prepare(new Component { name = name }, root);
Check(root.gameObject.Components.Count == 0, "HUD, prefab and lookalike names are ignored");

var shared = new Material { name = "matHealthSubBar", shader = new() { name = "UI/Healthbar" } };
var fill = Add(root, shared);
var nested = Add(fill.transform, shared);
var backdrop = Add(root, new Material { name = "Backdrop", shader = shared.shader });
var custom = Add(root, new Material { name = shared.name, shader = new() { name = "Custom" } });
var missing = Add(root, new Material { name = shared.name });
root.Children.Add(new RectTransform());
Plugin.Prepare(combat, root);
Plugin.Prepare(combat, root);
var watcher = root.GetComponent<SegmentWatcher>();
Check(watcher && root.gameObject.Components.Count == 1, "Preparing the same bar twice creates one watcher");
Send(watcher, "OnEnable");
Check(fill.material == null && fill.Writes == 1, "The existing fill is reset on the first enable");
Check(nested.Writes + backdrop.Writes + custom.Writes + missing.Writes == 0 &&
      nested.material == shared && shared.name == "matHealthSubBar" && shared.shader.name == "UI/Healthbar",
      "Decorations, other shaders, nested images and the shared asset are preserved");

var shield = Add(root, shared);
Send(watcher, "OnTransformChildrenChanged");
Check(shield.Writes == 1 && shield.material == null && fill.Writes == 1,
      "A new shield is corrected without rewriting the existing fill");
fill.material = shared;
Send(watcher, "OnEnable");
Check(fill.material == null && fill.Writes == 3 && shield.Writes == 1, "Reused bars are corrected on reactivation");
Send(plugin, "OnDestroy");
var later = Add(root, shared);
Send(watcher, "OnTransformChildrenChanged");
Check(later.Writes == 0, "Watchers stop making changes when the plugin is unloaded");
