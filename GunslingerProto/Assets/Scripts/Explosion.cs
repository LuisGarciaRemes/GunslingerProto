using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    private Vector2 m_pos;
    private int m_width = -1;
    private int m_height = -1;
    private int m_dmg = 0;

    public void StopAnimation()
    {
        Destroy(this.gameObject);
    }

    public void SetStats(Vector2 i_pos, int i_height, int i_width, int i_dmg)
    {
        m_pos = i_pos;
        m_height = i_height;
        m_width = i_width;
        m_dmg = i_dmg;
    }

    public void DealDamage()
    {
        Tile currTile;
        for (int i = (int)(m_pos.x - m_width); i <= (int)(m_pos.x + m_width); i++)
        {
            for (int j = (int)(m_pos.y - m_height); j <= (int)(m_pos.y + m_height); j++)
            {
                currTile = BattleManager.m_instance.GetGrid().GetTile(new Vector2(i, j));

                if (currTile && currTile.GetOccupyingObject())
                {
                    if (currTile.GetOccupyingObject().GetComponent<HealthBar>())
                    {
                        currTile.GetOccupyingObject().GetComponent<HealthBar>().ModifyHealth(-m_dmg);
                    }
                }
            }
        }
        MusicManager.m_instance.PlayExplosion();
    }
}
