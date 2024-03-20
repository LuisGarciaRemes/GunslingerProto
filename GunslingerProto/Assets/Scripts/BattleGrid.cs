using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleGrid : MonoBehaviour
{
    public enum Mode {Static, East, West }

    [SerializeField] private Tile[] tiles;
    [SerializeField] private int rows;
    [SerializeField] private int cols;
    [SerializeField] private Mode m_Mode = Mode.Static;
    private bool m_ShouldUpdate = false;

    public int GetRows()
    {
        return rows;
    }

    public int GetCols()
    {
        return cols;
    }

    public Tile GetTile(Vector2 i_tile)
    {
        int num = (int)(i_tile.x * rows + i_tile.y);

        if (num >= tiles.Length || num < 0)
        {
            return null;
        }

        return tiles[num];
    }

    public void SetMode(Mode inMode)
    {
        m_Mode = inMode;

        if(inMode != Mode.Static)
        {
            m_ShouldUpdate = true;
        }
        else
        {
            m_ShouldUpdate = false;
        }
    }

    private void Update()
    {
        if(m_ShouldUpdate)
        {
            switch (m_Mode)
            {
                case (Mode.East):
                    break;
                case (Mode.West):
                    break;
                default:
                    break;
            }
        }
    }
}
