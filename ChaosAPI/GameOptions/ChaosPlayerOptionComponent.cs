using System;
using ChaosAPI.GameOptions.OptionTypes;
using Il2CppInterop.Runtime.Attributes;
using Reactor.Utilities.Attributes;
using UnityEngine;

namespace ChaosAPI.GameOptions;

/// <summary>
/// Component added onto options generated via ChaosAPI. This allows developers to hook patches onto options in general, without using a list.
/// </summary>
/// <param name="cppPtr">The pointer to the C++ object.</param>
[RegisterInIl2Cpp]
public class ChaosPlayerOptionComponent(IntPtr cppPtr) : MonoBehaviour(cppPtr)
{
    /// <summary>
    /// Gets or sets the <see cref="ModdedPlayerOption"/> associated with the object.
    /// </summary>
    [HideFromIl2Cpp]
    public ModdedPlayerOption PlayerOption { get; set; }
}
