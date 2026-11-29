using System;

namespace ChaosAPI.Keybinds;

/// <summary>
/// Used to mark a class for <see cref="ChaosKeybind"/>s registration.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public class RegisterCustomKeybindsAttribute : Attribute;
