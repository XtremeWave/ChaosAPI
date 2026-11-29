using System;
using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using Reactor.Utilities.ImGui;
using UnityEngine;

namespace ChaosAPI.Example;

[RegisterInIl2Cpp]
public class ChaosDebugWindow(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    [HideFromIl2Cpp]
    public DragWindow DebuggingWindow { get; } = new(
        new Rect(10, 10, 0, 0),
        "CHAOS API DEBUGGING",
        () =>
        {
        })
    {
        Enabled = true,
    };

    public void OnGUI()
    {
        DebuggingWindow.OnGUI();
    }
}
