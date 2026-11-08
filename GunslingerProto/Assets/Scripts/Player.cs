using UnityEngine;

public class Player : GridActor
{
    [SerializeField] private float m_fireRate = 0.5f;
    [SerializeField] private float m_fireDamage = 1f;
    [SerializeField] private int m_dynamiteRange = 3;
    [SerializeField] private HealthBar m_healthBar;
    [SerializeField] private DynamiteStick m_dynamite;

    private float m_fireTimer;
    private bool m_canFire = true;

    protected override void Awake()
    {
        m_team = GridTeam.Player;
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
        UpdateMovement();
        UpdateFire();
        CheckSwitchSides();
        UpdateThrowDynamite();
    }

    private void UpdateThrowDynamite()
    {
        if (!Input.GetKeyDown(KeyCode.Q) || IsBusy || Grid == null || m_dynamite == null)
        {
            return;
        }

        Vector2Int damageCell = Cell + new Vector2Int(GridFacingUtil.ColumnStep(Facing) * m_dynamiteRange, 0);
        damageCell.x = Mathf.Clamp(damageCell.x, 0, Grid.Columns - 1);
        damageCell.y = Mathf.Clamp(damageCell.y, 0, Grid.Rows - 1);

        DynamiteStick stick = Instantiate(m_dynamite, Grid.GridToWorld(Cell, 0.35f), Quaternion.identity);
        stick.Launch(Grid, Cell, damageCell);
    }

    public void UpdateFire()
    {
        if (m_canFire)
        {
            if (Input.GetKeyDown(KeyCode.Space) && !IsBusy && m_anim != null && !m_anim.GetBool("shouldFire"))
            {
                m_canFire = false;
                m_anim.SetBool("shouldFire", true);
            }
        }
        else
        {
            if (m_fireTimer >= m_fireRate)
            {
                m_canFire = true;
                m_fireTimer = 0.0f;
            }
            else
            {
                m_fireTimer += Time.deltaTime;
            }
        }
    }

    public void UpdateMovement()
    {
        if (IsBusy || (m_anim != null && m_anim.GetBool("shouldFire")))
        {
            return;
        }

        Vector2Int delta = Vector2Int.zero;

        var layout = BattleManager.m_instance.GetLayout();

        switch(BattleManager.m_instance.GetLayout())
        {
            case BattleLayout.Ground:
                {
                    if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                    {
                        delta = new Vector2Int(0, 1);
                    }
                    else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                    {
                        delta = new Vector2Int(0, -1);
                    }
                    else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                    {
                        delta = new Vector2Int(-1, 0);
                    }
                    else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                    {
                        delta = new Vector2Int(1, 0);
                    }
                    break;
                }
            case BattleLayout.ShipIntoDepth:
                {
                    if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
                    {
                        delta = new Vector2Int(1, 0);
                    }
                    else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
                    {
                        delta = new Vector2Int(-1, 0);
                    }
                    else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
                    {
                        delta = new Vector2Int(0, 1);
                    }
                    else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
                    {
                        delta = new Vector2Int(0, -1);
                    }
                    break;
                }
        }

        if (delta != Vector2Int.zero)
        {
            TryStep(delta);
        }
    }

    public void CheckSwitchSides()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && !IsBusy && (m_anim == null || !m_anim.GetBool("shouldFire")))
        {
            ToggleFacing();
        }
    }

    public void StopFireAnim()
    {
        if (m_anim != null)
        {
            m_anim.SetBool("shouldFire", false);
        }
    }

    public void StopMoveAnim()
    {
        if (!IsBusy && m_anim != null)
        {
            m_anim.SetBool("shouldMove", false);
        }
    }

    public void MovePlayer()
    {
        // Position is tweened in GridActor. Kept for the existing animation event.
    }

    public void FireBulltet()
    {
        if (MusicManager.m_instance != null)
        {
            MusicManager.m_instance.PlaySingleRifle();
        }

        GridHitscan.FireAlongRow(Grid, Cell, Facing, m_fireDamage);
    }
}
