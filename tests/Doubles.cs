// Only the scene graph and material assignments have state. No native calls or game files.
using System;
using System.Collections.Generic;

namespace UnityEngine
{
    public class Object
    {
        public string name;
        public static implicit operator bool(Object value) => value != null;
    }

    public class Component : Object
    {
        public Transform transform;
        public GameObject gameObject => transform.Owner;
        public Component GetComponent(Type type) => gameObject.Components.Find(type.IsInstanceOfType);
        public T GetComponent<T>() where T : Component => (T)GetComponent(typeof(T));
    }

    public class GameObject(Transform owner)
    {
        public readonly List<Component> Components = new();
        public T AddComponent<T>() where T : Component, new()
        {
            var component = new T { transform = owner };
            Components.Add(component);
            return component;
        }
    }

    public class Transform : Component
    {
        public readonly GameObject Owner;
        public readonly List<Transform> Children = new();
        public Transform() { transform = this; Owner = new GameObject(this); }
        public int childCount => Children.Count;
        public Transform GetChild(int index) => Children[index];
    }

    public class Image(Material initial) : Component
    {
        public int Writes { get; private set; }
        private Material assigned = initial;
        public Material material
        {
            get => assigned;
            set { assigned = value; Writes++; }
        }
    }

    public class Material : Object { public Object shader; }
    public class RectTransform : Transform { }
    public class MonoBehaviour : Component { }
    public class DisallowMultipleComponent : Attribute { }
    public enum RuntimePlatform { Other, WindowsPlayer }
    public static class Application { public static RuntimePlatform platform => RuntimePlatform.Other; }
    public static class Time { public static int frameCount => 1; }
}

namespace BepInEx
{
    public class BepInPlugin : Attribute { public BepInPlugin(string id, string name, string version) { } }
    public class BepInProcess : Attribute { public BepInProcess(string process) { } }
    public class BaseUnityPlugin : UnityEngine.MonoBehaviour
    {
        protected BaseUnityPlugin Logger => this;
        public void LogInfo(string message) { }
        public void LogWarning(string message) => throw new Exception(message);
        public void LogError(string message) => throw new Exception(message);
    }
}

namespace HarmonyLib
{
    public class HarmonyMethod { public HarmonyMethod(Type type, string method) { } }
    public class Harmony
    {
        public Harmony(string id) { }
        public void Patch(System.Reflection.MethodInfo start, HarmonyMethod prefix) =>
            throw new InvalidOperationException("Unexpected attempt to patch the game");
        public void UnpatchSelf() { }
    }
}
