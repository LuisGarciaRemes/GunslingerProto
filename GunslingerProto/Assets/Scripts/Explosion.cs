using UnityEngine;

public class Explosion : MonoBehaviour
{
    private Vector2Int m_pos;
    private int m_width;
    private int m_height;
    private int m_dmg;

    public void StopAnimation()
    {
        Destroy(gameObject);
    }

    public void SetStats(Vector2 i_pos, int i_height, int i_width, int i_dmg)
    {
        SetStats(Vector2Int.RoundToInt(i_pos), i_height, i_width, i_dmg);
    }

    public void SetStats(Vector2Int i_pos, int i_height, int i_width, int i_dmg)
    {
        m_pos = i_pos;
        m_height = i_height;
        m_width = i_width;
        m_dmg = i_dmg;
    }

    public void DealDamage()
    {
        BattleGrid grid = BattleGrid.Instance != null
            ? BattleGrid.Instance
            : BattleManager.m_instance != null ? BattleManager.m_instance.GetGrid() : null;

        if (grid == null)
        {
            return;
        }

        for (int i = m_pos.x - m_width; i <= m_pos.x + m_width; i++)
        {
            for (int j = m_pos.y - m_height; j <= m_pos.y + m_height; j++)
            {
                if (!grid.TryGetTile(new Vector2Int(i, j), out Tile tile) || tile.OccupyingObject == null)
                {
                    continue;
                }

                HealthBar bar = tile.OccupyingObject.GetComponent<HealthBar>();
                if (bar != null)
                {
                    bar.ModifyHealth(-m_dmg);
                }
            }
        }

        if (MusicManager.m_instance != null)
        {
            MusicManager.m_instance.PlayExplosion();
        }
    }
}
