using UnityEngine;

public static class GridHitscan
{
    public static HealthBar FireAlongRow(BattleGrid grid, Vector2Int origin, GridFacing facing, float damage)
    {
        if (grid == null)
        {
            return null;
        }

        int step = GridFacingUtil.ColumnStep(facing);
        for (int col = origin.x + step; col >= 0 && col < grid.Columns; col += step)
        {
            if (!grid.TryGetTile(new Vector2Int(col, origin.y), out Tile tile))
            {
                break;
            }

            if (tile.BlocksLoS)
            {
                break;
            }

            GameObject occupant = tile.OccupyingObject;
            if (occupant == null)
            {
                continue;
            }

            HealthBar bar = occupant.GetComponent<HealthBar>();
            if (bar != null)
            {
                bar.ModifyHealth(-damage);
                return bar;
            }

            break;
        }

        return null;
    }
}
