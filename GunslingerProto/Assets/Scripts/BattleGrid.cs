using UnityEngine;

public class BattleGrid : MonoBehaviour
{
    public static BattleGrid Instance { get; private set; }

    [SerializeField] private GridLevel m_level;
    [SerializeField] private Tile m_tilePrefab;
    [SerializeField] private Sprite m_tileSprite;
    [SerializeField] private BattleLayout m_layoutOverride = BattleLayout.Custom;
    [Tooltip("Fallback size if no GridLevel is assigned.")]
    [SerializeField] private int m_fallbackColumns = 8;
    [SerializeField] private int m_fallbackRows = 4;
    [SerializeField] private Vector2 m_fallbackCellSize = new Vector2(3.2f, 4f);

    private Tile[] m_tiles;
    private int m_columns;
    private int m_rows;
    private Vector2 m_cellSize;

    public GridLevel Level => m_level;
    public int Columns => m_columns;
    public int Rows => m_rows;
    public Vector2 CellSize => m_cellSize;

    public int GetCols() => m_columns;
    public int GetRows() => m_rows;

    private void Awake()
    {
        Instance = this;
        Rebuild();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    [ContextMenu("Rebuild Grid")]
    public void Rebuild()
    {
        ApplyLayout();
        ReadSize();
        ClearExistingTiles();
        m_tiles = new Tile[m_columns * m_rows];

        for (int col = 0; col < m_columns; col++)
        {
            for (int row = 0; row < m_rows; row++)
            {
                Vector2Int coord = new Vector2Int(col, row);
                Tile tile = CreateTile(coord);
                bool blocked = m_level != null && m_level.IsBlocked(coord);
                tile.Configure(coord, !blocked, blocked);
                tile.transform.localPosition = LocalCellCenter(coord);
                FitTileToCell(tile);
                m_tiles[Index(col, row)] = tile;
            }
        }
    }

    public bool InBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < m_columns && cell.y >= 0 && cell.y < m_rows;
    }

    public bool TryGetTile(Vector2Int cell, out Tile tile)
    {
        if (!InBounds(cell) || m_tiles == null)
        {
            tile = null;
            return false;
        }

        tile = m_tiles[Index(cell.x, cell.y)];
        return tile != null;
    }

    public Tile GetTile(Vector2Int cell)
    {
        TryGetTile(cell, out Tile tile);
        return tile;
    }

    public Tile GetTile(Vector2 cell)
    {
        return GetTile(Vector2Int.RoundToInt(cell));
    }

    public Vector3 LocalCellCenter(Vector2Int cell)
    {
        float x = (cell.x - (m_columns - 1) * 0.5f) * m_cellSize.x;
        float z = (cell.y - (m_rows - 1) * 0.5f) * m_cellSize.y;
        return new Vector3(x, 0f, z);
    }

    /// <summary>
    /// World position of a cell. standHeight is along the grid's up axis so ship
    /// layouts that pitch/yaw the playfield still stand actors off the panels.
    /// </summary>
    public Vector3 GridToWorld(Vector2Int cell, float standHeight = 0f)
    {
        return transform.TransformPoint(LocalCellCenter(cell) + Vector3.up * standHeight);
    }

    public bool WorldToGrid(Vector3 world, out Vector2Int cell)
    {
        Vector3 local = transform.InverseTransformPoint(world);
        int col = Mathf.RoundToInt(local.x / m_cellSize.x + (m_columns - 1) * 0.5f);
        int row = Mathf.RoundToInt(local.z / m_cellSize.y + (m_rows - 1) * 0.5f);
        cell = new Vector2Int(col, row);
        return InBounds(cell);
    }

    public bool CanEnter(Vector2Int cell, GridTeam team)
    {
        if (!TryGetTile(cell, out Tile tile))
        {
            return false;
        }

        if (!tile.Walkable || !tile.IsVacant)
        {
            return false;
        }

        if (m_level != null && !m_level.TeamCanEnter(team, cell))
        {
            return false;
        }

        return true;
    }

    public bool TryOccupy(GameObject actor, Vector2Int cell, GridTeam team)
    {
        if (actor == null || !CanEnter(cell, team))
        {
            return false;
        }

        GetTile(cell).SetOccupyingObject(actor);
        return true;
    }

    public void Vacate(Vector2Int cell, GameObject actor)
    {
        if (!TryGetTile(cell, out Tile tile))
        {
            return;
        }

        if (tile.OccupyingObject == actor)
        {
            tile.SetOccupyingObject(null);
        }
    }

    public bool TryMove(GameObject actor, Vector2Int from, Vector2Int to, GridTeam team)
    {
        if (actor == null || from == to)
        {
            return false;
        }

        if (!TryGetTile(from, out Tile fromTile) || fromTile.OccupyingObject != actor)
        {
            return false;
        }

        if (!CanEnter(to, team))
        {
            return false;
        }

        fromTile.SetOccupyingObject(null);
        GetTile(to).SetOccupyingObject(actor);
        return true;
    }

    private void ApplyLayout()
    {
        BattleLayout layout = m_layoutOverride;
        if (layout == BattleLayout.Custom && m_level != null)
        {
            layout = m_level.Layout;
        }

        switch (layout)
        {
            case BattleLayout.Ground:
                transform.localRotation = Quaternion.identity;
                break;
            case BattleLayout.ShipIntoDepth:
                transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
                break;
        }
    }

    private void ReadSize()
    {
        if (m_level != null)
        {
            m_columns = m_level.Columns;
            m_rows = m_level.Rows;
            m_cellSize = m_level.CellSize;
        }
        else
        {
            m_columns = Mathf.Max(1, m_fallbackColumns);
            m_rows = Mathf.Max(1, m_fallbackRows);
            m_cellSize = m_fallbackCellSize;
        }
    }

    private int Index(int col, int row)
    {
        return col * m_rows + row;
    }

    private void ClearExistingTiles()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            Transform child = transform.GetChild(i);
            if (child.GetComponent<Tile>() != null)
            {
                DestroyImmediate(child.gameObject);
            }
        }
    }

    private Tile CreateTile(Vector2Int coord)
    {
        Tile tile;
        if (m_tilePrefab != null)
        {
            tile = Instantiate(m_tilePrefab, transform);
        }
        else
        {
            GameObject go = new GameObject($"({coord.x},{coord.y})");
            go.transform.SetParent(transform, false);
            go.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var renderer = go.AddComponent<SpriteRenderer>();
            renderer.sprite = m_tileSprite;
            renderer.sortingOrder = -46;
            tile = go.AddComponent<Tile>();
        }

        return tile;
    }

    private void FitTileToCell(Tile tile)
    {
        var renderer = tile.GetComponent<SpriteRenderer>();
        if (renderer == null || renderer.sprite == null)
        {
            return;
        }

        Vector3 size = renderer.sprite.bounds.size;
        if (size.x < 0.0001f || size.y < 0.0001f)
        {
            return;
        }

        tile.transform.localScale = new Vector3(
            m_cellSize.x / size.x,
            m_cellSize.y / size.y,
            1f);
    }
}
