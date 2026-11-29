using UnityEngine;

namespace ChaosAPI.Events.Chaos;

/// <summary>
/// Event fired by Chaos API to adjust the UI buttons at the top right of the screen.
/// </summary>
/// <param name="topUiRow">The <see cref="GameObject"/> for the top UI row.</param>
/// <param name="secondUiRow">The <see cref="GameObject"/> for the second UI row.</param>
public class UiButtonPostResetEvent(GameObject topUiRow, GameObject secondUiRow) : ChaosEvent
{
    /// <summary>
    /// Gets the <see cref="GameObject"/> parent for the very top UI row.
    /// </summary>
    public GameObject MainTopUiRow => topUiRow;

    /// <summary>
    /// Gets the <see cref="GameObject"/> parent for the second top UI row.
    /// </summary>
    public GameObject SecondTopUiRow => secondUiRow;
}
