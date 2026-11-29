using ChaosAPI.Keybinds;
using Rewired;

namespace ChaosAPI.Example;

[RegisterCustomKeybinds]
public static class ExampleKeybinds
{
    public static ChaosKeybind NeutralWinKeybind { get; } = new("Neutral Win", KeyboardKeyCode.C, ControllerButton.RightStick, [ModifierKey.Shift]);
}
