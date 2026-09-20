using System.Collections;
using UnityEngine;

public abstract class GridActor : MonoBehaviour
{
    [SerializeField] private Vector2Int m_cell;
    [SerializeField] private GridFacing m_facing = GridFacing.East;
    [SerializeField] private float m_standHeight = 1.25f;
    [SerializeField] private float m_moveDuration = 0.35f;
    [SerializeField] protected GridTeam m_team = GridTeam.Neutral;

    private bool m_busy;
    private Coroutine m_moveRoutine;
    private DynamicRenderOrder m_orderScript;
    protected Animator m_anim;
    protected SpriteRenderer m_renderer;

    public Vector2Int Cell => m_cell;
    public GridFacing Facing => m_facing;
    public GridTeam Team => m_team;
    public bool IsBusy => m_busy;
    public float StandHeight => m_standHeight;

    protected BattleGrid Grid
    {
        get
        {
            if (BattleGrid.Instance != null)
            {
                return BattleGrid.Instance;
            }

            return BattleManager.m_instance != null ? BattleManager.m_instance.GetGrid() : null;
        }
    }

    protected virtual void Awake()
    {
        m_anim = GetComponent<Animator>();
        m_renderer = GetComponent<SpriteRenderer>();
        m_orderScript = GetComponent<DynamicRenderOrder>();
    }

    protected virtual void Start()
    {
        BattleGrid grid = Grid;
        if (grid == null)
        {
            Debug.LogError($"{name} has no BattleGrid.", this);
            return;
        }

        if (!grid.TryOccupy(gameObject, m_cell, m_team))
        {
            if (grid.TryGetTile(m_cell, out Tile tile) && tile.IsVacant)
            {
                tile.SetOccupyingObject(gameObject);
            }
            else
            {
                Debug.LogWarning($"{name} could not occupy {m_cell}.", this);
            }
        }

        SnapToCell();
        ApplyFacingVisual();
    }

    protected virtual void OnDestroy()
    {
        if (Grid != null)
        {
            Grid.Vacate(m_cell, gameObject);
        }
    }

    public Vector2Int GetPosition()
    {
        return m_cell;
    }

    public void SetFacing(GridFacing facing)
    {
        m_facing = facing;
        ApplyFacingVisual();
        SnapToCell();
    }

    public void ToggleFacing()
    {
        SetFacing(m_facing == GridFacing.East ? GridFacing.West : GridFacing.East);
    }

    public bool FaceTowardColumn(int column)
    {
        if (column == m_cell.x)
        {
            return false;
        }

        GridFacing next = column > m_cell.x ? GridFacing.East : GridFacing.West;
        if (next == m_facing)
        {
            return false;
        }

        SetFacing(next);
        return true;
    }

    public bool TryStep(Vector2Int delta)
    {
        if (m_busy || delta == Vector2Int.zero)
        {
            return false;
        }

        Vector2Int destination = m_cell + delta;
        BattleGrid grid = Grid;
        if (grid == null || !grid.TryMove(gameObject, m_cell, destination, m_team))
        {
            return false;
        }

        Vector2Int from = m_cell;
        m_cell = destination;
        if (m_moveRoutine != null)
        {
            StopCoroutine(m_moveRoutine);
        }

        m_moveRoutine = StartCoroutine(MoveRoutine(from, destination));
        return true;
    }

    public void SnapToCell()
    {
        BattleGrid grid = Grid;
        if (grid == null)
        {
            return;
        }

        transform.position = grid.GridToWorld(m_cell, m_standHeight);
        RefreshRenderOrder();
    }

    protected virtual void ApplyFacingVisual()
    {
        if (m_renderer != null)
        {
            m_renderer.flipX = m_facing == GridFacing.West;
        }
    }

    protected virtual void OnMoveBegan()
    {
        if (m_anim != null)
        {
            m_anim.SetBool("shouldMove", true);
        }
    }

    protected virtual void OnMoveEnded()
    {
        if (m_anim != null)
        {
            m_anim.SetBool("shouldMove", false);
        }
    }

    protected void RefreshRenderOrder()
    {
        m_orderScript?.SetRenderOrder(0f, 0f);
    }

    private IEnumerator MoveRoutine(Vector2Int from, Vector2Int to)
    {
        m_busy = true;
        OnMoveBegan();

        BattleGrid grid = Grid;
        Vector3 start = grid.GridToWorld(from, m_standHeight);
        Vector3 end = grid.GridToWorld(to, m_standHeight);
        float duration = Mathf.Max(0.01f, m_moveDuration);
        float t = 0f;

        while (t < duration)
        {
            t += Time.deltaTime;
            float u = Mathf.Clamp01(t / duration);
            transform.position = Vector3.Lerp(start, end, u);
            RefreshRenderOrder();
            yield return null;
        }

        transform.position = end;
        RefreshRenderOrder();
        m_busy = false;
        m_moveRoutine = null;
        OnMoveEnded();
    }
}
