using UnityEngine;

public class DynamiteStick : MonoBehaviour
{
    [SerializeField] private float m_flightTime = 0.55f;
    [SerializeField] private float m_arcHeight = 3.5f;
    [SerializeField] private float m_rotSpeed = 5;
    [SerializeField] private Explosion m_explosion;
    [SerializeField] private Vector3 m_explosionscale;
    [SerializeField] private Vector2 m_damageDim;
    [SerializeField] private int m_dmg = 5;

    private BattleGrid m_grid;
    private Vector2Int m_damagePos;
    private Vector3 m_start;
    private Vector3 m_end;
    private Vector3 m_up;
    private float m_elapsed;
    private bool m_launched;

    private void Update()
    {
        if (!m_launched)
        {
            return;
        }

        m_elapsed += Time.deltaTime;
        float u = Mathf.Clamp01(m_elapsed / Mathf.Max(0.01f, m_flightTime));
        Vector3 pos = Vector3.Lerp(m_start, m_end, u);
        pos += m_up * (4f * m_arcHeight * u * (1f - u));
        transform.position = pos;
        transform.Rotate(0f, 0f, m_rotSpeed);

        var renderer = GetComponent<SpriteRenderer>();
        if (renderer != null)
        {
            renderer.enabled = true;
        }

        if (u >= 1f)
        {
            Explosion explosion = Instantiate(m_explosion, transform.position, Quaternion.identity);
            explosion.SetStats(m_damagePos, (int)m_damageDim.y, (int)m_damageDim.x, m_dmg);
            explosion.transform.localScale = m_explosionscale;
            Destroy(gameObject);
        }
    }

    public void Launch(BattleGrid grid, Vector2Int from, Vector2Int damageCell)
    {
        m_grid = grid;
        m_damagePos = damageCell;
        m_up = grid != null ? grid.transform.up : Vector3.up;
        m_start = grid != null ? grid.GridToWorld(from, 0.35f) : transform.position;
        m_end = grid != null ? grid.GridToWorld(damageCell, 0.35f) : transform.position;
        m_elapsed = 0f;
        m_launched = true;
        transform.position = m_start;
    }

    public void flipdirection()
    {
        // Kept for any leftover callers; Launch() sets travel from grid cells.
    }

    public void SetDamagePos(Vector2 i_pos)
    {
        m_damagePos = Vector2Int.RoundToInt(i_pos);
    }
}
