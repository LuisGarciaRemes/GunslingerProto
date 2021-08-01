using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotEnemy : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private HealthBar m_healthBar;
    private DynamicRenderOrder m_orderScript;
    [SerializeField] private Vector2 m_curPos;
    [SerializeField] private Vector3 m_spriteOffset;
    [SerializeField] private float m_moveDelay = 1.0f;
    [SerializeField] private float m_moveTimer = 0.0f;
    [SerializeField] private bool m_canMove = false;
    private Animator m_anim;

    void Start()
    {
        m_anim = GetComponent<Animator>();
        m_healthBar.Initialize();
        m_orderScript = GetComponent<DynamicRenderOrder>();
        transform.position = BattleManager.m_instance.GetGrid().GetTile(m_curPos).transform.position + m_spriteOffset;
        BattleManager.m_instance.GetGrid().GetTile(m_curPos).SetOccupyingObject(this.gameObject);
        m_orderScript.SetRenderOrder(-m_spriteOffset.y);
    }

    // Update is called once per frame
    void Update()
    {
        if (m_healthBar.IsDead())
        {
            BattleManager.m_instance.GetGrid().GetTile(m_curPos).SetOccupyingObject(null);
            Destroy(this.gameObject);
        }

        if (!m_anim.GetBool("IsFlashing") && !m_anim.GetBool("IsShooting") && BattleManager.m_instance.GetPlayer().GetPosition().y == m_curPos.y)
        {
            CheckFlip();      
            m_anim.SetBool("IsFlashing", true);
            StartCoroutine(PlayWarningAfterDelay(0.5f));
        }

        if (!m_canMove)
        {
            if (m_moveTimer >= m_moveDelay)
            {
                m_canMove = true;
            }
            else
            {
                m_moveTimer += Time.deltaTime;
            }
        }

        if (m_canMove && !m_anim.GetBool("IsFlashing") && !m_anim.GetBool("IsShooting"))
        {          
            if (BattleManager.m_instance.GetPlayer().GetPosition().y != m_curPos.y)
            {
                CheckFlip();
                SeekLineOfSight();            
            }
        }
     
    }

    void SeekLineOfSight()
    {
        Vector2 movement = new Vector2(0, 0);

        if (BattleManager.m_instance.GetPlayer().GetPosition().y > m_curPos.y)
        {
            movement.y = 1;
        }
        else if (BattleManager.m_instance.GetPlayer().GetPosition().y < m_curPos.y)
        {
            movement.y = -1;
        }
        
        if((BattleManager.m_instance.GetPlayer().GetPosition().x == m_curPos.x && BattleManager.m_instance.GetPlayer().GetPosition().y == m_curPos.y) || !BattleManager.m_instance.GetGrid().GetTile(m_curPos + movement).IsVacant())
        {
            movement.y = 0;
            switch (Random.Range(0,2))
            {
                case 0:
                    movement.x = -1;
                    break;
                case 1:
                    movement.x = 1;
                    break;
                default:
                    break;
            }
        }

        if (m_curPos.y + movement.y < BattleManager.m_instance.GetGrid().GetRows() && m_curPos.y + movement.y >= 0 && m_curPos.x + movement.x >= 0 && m_curPos.x + movement.x < BattleManager.m_instance.GetGrid().GetCols())
        {
            if (BattleManager.m_instance.GetGrid().GetTile(m_curPos + movement).IsVacant())
            {
                BattleManager.m_instance.GetGrid().GetTile(m_curPos).SetOccupyingObject(null);
                m_curPos += movement;
                transform.position = BattleManager.m_instance.GetGrid().GetTile(m_curPos).transform.position + m_spriteOffset;
                BattleManager.m_instance.GetGrid().GetTile(m_curPos).SetOccupyingObject(this.gameObject);
                StartMoveTimer();
            }         
        }

        m_orderScript.SetRenderOrder(-m_spriteOffset.y);
    }

    public void ShiftX(float i_x)
    {
        if(!GetComponent<SpriteRenderer>().flipX)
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
        m_anim.SetBool("IsShooting", false);
        StartMoveTimer();
    }

    public void Fire()
    {
        MusicManager.m_instance.PlayMultiShot();
        int direction = 0;

        if (GetComponent<SpriteRenderer>().flipX)
        {
            direction = -1;
        }
        else
        {
            direction = 1;
        }

        Tile currTile;

        for (int i = (int)m_curPos.x + direction; i < BattleManager.m_instance.GetGrid().GetCols();)
        {
            currTile = BattleManager.m_instance.GetGrid().GetTile(new Vector2(i, m_curPos.y));

            if (!currTile)
            {
                break;
            }

            if (currTile.GetOccupyingObject())
            {
                if (currTile.GetOccupyingObject().GetComponent<HealthBar>())
                {
                    currTile.GetOccupyingObject().GetComponent<HealthBar>().ModifyHealth(-5.0f);
                }

                break;
            }

            i += direction;
        }
    }
    public void StopFlashing()
    {
        m_anim.SetBool("IsFlashing", false);
        m_anim.SetBool("IsShooting", true);
    }

    public void CheckFlip()
    {
        if (BattleManager.m_instance.GetPlayer().GetPosition().x > m_curPos.x && GetComponent<SpriteRenderer>().flipX)
        {
            GetComponent<SpriteRenderer>().flipX = false;
        }
        else if (BattleManager.m_instance.GetPlayer().GetPosition().x < m_curPos.x && !GetComponent<SpriteRenderer>().flipX)
        {
            GetComponent<SpriteRenderer>().flipX = true;
        }
    }

    private void StartMoveTimer()
    {
        m_moveTimer = 0.0f;
        m_canMove = false;
    }

    IEnumerator PlayWarningAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        MusicManager.m_instance.PlayWarning();
    }

}
