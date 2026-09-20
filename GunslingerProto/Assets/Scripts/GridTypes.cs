using UnityEngine;

public enum GridFacing
{
    East,
    West
}

public enum GridTeam
{
    Neutral,
    Player,
    Enemy
}

/// <summary>
/// How the battle grid sits in the world. Local +X is always increasing column
/// (facing East / fire axis). Local +Z is increasing row (strafe). Local +Y is
/// standing height. Presets only rotate this transform; combat logic stays 2D.
/// </summary>
public enum BattleLayout
{
    /// <summary>Use the transform rotation as authored in the scene.</summary>
    Custom,
    /// <summary>Identity. Columns run left-right, rows run into the scene. MMBN-style ground fight.</summary>
    Ground,
    /// <summary>
    /// Yaw -90°. Column 0 sits near a camera on -Z; East fires into +Z (foreground to background).
    /// Swap this in for ship battles without changing actor code.
    /// </summary>
    ShipIntoDepth
}

public static class GridFacingUtil
{
    public static int ColumnStep(GridFacing facing)
    {
        return facing == GridFacing.West ? -1 : 1;
    }
}
