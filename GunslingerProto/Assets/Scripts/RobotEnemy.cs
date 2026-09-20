using System.Collections;
using UnityEngine;

public class RobotEnemy : GridActor
{
    [SerializeField] private HealthBar m_healthBar;
    [SerializeField] private float m_shotDamage = 5f;

    protected override void Awake()
    {
        m_team = GridTeam.Enemy;
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        if (m_healthBar != null)
        {
            m_healthBar.Initialize();
        }
    }

    private void Update()
    {
        if (m_healthBar != null && m_healthBar.IsDead())
        {
            Destroy(gameObject);
            return;
        }

        Player player = BattleManager.m_instance != null ? BattleManager.m_instance.GetPlayer() : null;
        if (player == null || m_anim == null)
        {
            return;
        }

        if (!m_anim.GetBool("IsFlashing") && !m_anim.GetBool("IsShooting") && player.Cell.y == Cell.y)
        {
            FaceTowardColumn(player.Cell.x);
            m_anim.SetBool("IsFlashing", true);
            StartCoroutine(PlayWarningAfterDelay(0.5f));
        }

        if (!IsBusy && !m_anim.GetBool("IsFlashing") && !m_anim.GetBool("IsShooting") && player.Cell.y != Cell.y)
        {
            FaceTowardColumn(player.Cell.x);
            SeekLineOfSight(player);
        }
    }

    void SeekLineOfSight(Player player)
    {
        Vector2Int movement = Vector2Int.zero;
        if (player.Cell.y > Cell.y)
        {
            movement.y = 1;
        }
        else if (player.Cell.y < Cell.y)
        {
            movement.y = -1;
        }

        Vector2Int next = Cell + movement;
        if (movement != Vector2Int.zero && !CanStep(next))
        {
            movement = Random.Range(0, 2) == 0 ? Vector2Int.left : Vector2Int.right;
        }

        TryStep(movement);
    }

    private bool CanStep(Vector2Int destination)
    {
        return Grid != null && Grid.CanEnter(destination, Team);
    }

    public void ShiftX(float i_x)
    {
        if (m_renderer != null && !m_renderer.flipX)
        {
            i_x *= -1;
        }

        transform.position += new Vector3(i_x, 0.0f, 0.0f);
    }

    public void ShiftY(float i_y)
    {
        transform.position += new Vector3(0.0f, i_y, 0.0f);
    }

    public void StopShooting()
    {
        if (m_anim != null)
        {
            m_anim.SetBool("IsShooting", false);
        }
    }

    public void Fire()
    {
        if (MusicManager.m_instance != null)
        {
            MusicManager.m_instance.PlayMultiShot();
        }

        GridHitscan.FireAlongRow(Grid, Cell, Facing, m_shotDamage);
    }

    public void StopFlashing()
    {
        m_anim.SetBool("IsFlashing", false);
        m_anim.SetBool("IsShooting", true);
    }

    public void CheckFlip()
    {
        Player player = BattleManager.m_instance != null ? BattleManager.m_instance.GetPlayer() : null;
        if (player != null)
        {
            FaceTowardColumn(player.Cell.x);
        }
    }

    IEnumerator PlayWarningAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (MusicManager.m_instance != null)
        {
            MusicManager.m_instance.PlayWarning();
        }
    }

    protected override void OnMoveBegan()
    {
    }

    protected override void OnMoveEnded()
    {
    }
}
