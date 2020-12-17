using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleGrid : MonoBehaviour
{

    [SerializeField] private Tile[] tiles;
    [SerializeField] private int rows;
    [SerializeField] private int cols;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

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
}
