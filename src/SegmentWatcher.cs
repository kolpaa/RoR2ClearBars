using UnityEngine;

namespace RoR2ClearBars;

// Unity sends these notifications even when the game adds a shield after the
// health bar was first shown. No Update loop or scan of other canvases is needed.
[DisallowMultipleComponent]
public sealed class SegmentWatcher : MonoBehaviour
{
    private void OnEnable() => Plugin.UpdateSegments(transform);
    private void OnTransformChildrenChanged() => Plugin.UpdateSegments(transform);
}
