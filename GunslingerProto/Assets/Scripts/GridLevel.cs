using UnityEngine;

[CreateAssetMenu(fileName = "GridLevel", menuName = "Gunslinger/Grid Level")]
public class GridLevel : ScriptableObject
{
    [SerializeField] private int m_columns = 8;
    [SerializeField] private int m_rows = 4;
    [Tooltip("Local X spacing between columns, local Z spacing between rows.")]
    [SerializeField] private Vector2 m_cellSize = new Vector2(3.2f, 4f);
    [SerializeField] private BattleLayout m_layout = BattleLayout.Ground;
    [Tooltip("If on, Player units stay in the player rectangle and Enemy units in the enemy rectangle (MMBN-style).")]
    [SerializeField] private bool m_restrictTeamsToAreas = true;
    [SerializeField] private Vector2Int m_playerMin = new Vector2Int(0, 0);
    [SerializeField] private Vector2Int m_playerMax = new Vector2Int(3, 3);
    [SerializeField] private Vector2Int m_enemyMin = new Vector2Int(4, 0);
    [SerializeField] private Vector2Int m_enemyMax = new Vector2Int(7, 3);
    [SerializeField] private Vector2Int[] m_blockedCells = new Vector2Int[0];
    [Header("Camera")]
    [SerializeField] private Vector3 m_CameraPosition;
    [SerializeField] private Vector3 m_CameraRotation;
    [SerializeField] private float m_FieldOfView;

    public Vector3 CameraPosition => m_CameraPosition;
    public Vector3 CameraRotation => m_CameraRotation;
    public float FieldOfView => m_FieldOfView;

    public int Columns => Mathf.Max(1, m_columns);
    public int Rows => Mathf.Max(1, m_rows);
    public Vector2 CellSize => m_cellSize;
    public BattleLayout Layout => m_layout;
    public bool RestrictTeamsToAreas => m_restrictTeamsToAreas;
    public Vector2Int[] BlockedCells => m_blockedCells;

    public bool InBounds(Vector2Int cell)
    {
        return cell.x >= 0 && cell.x < Columns && cell.y >= 0 && cell.y < Rows;
    }

    public bool IsBlocked(Vector2Int cell)
    {
        if (m_blockedCells == null)
        {
            return false;
        }

        for (int i = 0; i < m_blockedCells.Length; i++)
        {
            if (m_blockedCells[i] == cell)
            {
                return true;
            }
        }

        return false;
    }

    public bool TeamCanEnter(GridTeam team, Vector2Int cell)
    {
        if (!m_restrictTeamsToAreas || team == GridTeam.Neutral)
        {
            return true;
        }

        if (team == GridTeam.Player)
        {
            return InInclusiveRect(cell, m_playerMin, m_playerMax);
        }

        if (team == GridTeam.Enemy)
        {
            return InInclusiveRect(cell, m_enemyMin, m_enemyMax);
        }

        return true;
    }

    private void OnValidate()
    {
        m_columns = Mathf.Max(1, m_columns);
        m_rows = Mathf.Max(1, m_rows);
        m_cellSize.x = Mathf.Max(0.1f, m_cellSize.x);
        m_cellSize.y = Mathf.Max(0.1f, m_cellSize.y);
        m_playerMax.x = Mathf.Clamp(m_playerMax.x, 0, m_columns - 1);
        m_playerMax.y = Mathf.Clamp(m_playerMax.y, 0, m_rows - 1);
        m_enemyMax.x = Mathf.Clamp(m_enemyMax.x, 0, m_columns - 1);
        m_enemyMax.y = Mathf.Clamp(m_enemyMax.y, 0, m_rows - 1);
    }

    private static bool InInclusiveRect(Vector2Int cell, Vector2Int min, Vector2Int max)
    {
        return cell.x >= min.x && cell.x <= max.x && cell.y >= min.y && cell.y <= max.y;
    }
}
