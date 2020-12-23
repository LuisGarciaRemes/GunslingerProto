using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotEnemy : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private HealthBar m_healthBar;
    private DynamicRenderOrder m_orderScript;
    [SerializeField] private Vector2 curPos;
    [SerializeField] private Vector3 spriteOffset;
    private Animator m_anim;

    void Start()
    {
        m_anim = GetComponent<Animator>();
        m_healthBar.Initialize();
        m_orderScript = GetComponent<DynamicRenderOrder>();
        transform.position = BattleManager.m_instance.GetGrid().GetTile(curPos).transform.position + spriteOffset;
        BattleManager.m_instance.GetGrid().GetTile(curPos).SetOccupyingObject(this.gameObject);
        m_orderScript.SetRenderOrder(-spriteOffset.y);
    }

    // Update is called once per frame
    void Update()
    {
        if(m_healthBar.IsDead())
        {
            BattleManager.m_instance.GetGrid().GetTile(curPos).SetOccupyingObject(null);
            Destroy(this.gameObject);
        }

      if(!m_anim.GetBool("IsFlashing") && !m_anim.GetBool("IsShooting") && BattleManager.m_instance.GetPlayer().GetPosition().y == curPos.y)
        {
            m_anim.SetBool("IsFlashing", true);
        }
    }

    void Move()
    {
        Vector2 movement = new Vector2(0,0);

        switch(Random.Range(0,4))
        {
            case 0:
                movement = new Vector2(1,0);
                break;
            case 1:
                movement = new Vector2(-1, 0);
                break;
            case 2:
                movement = new Vector2(0, -1);
                break;
            case 3:
                movement = new Vector2(0, 1);
                break;
            default:
                break;
        }

        if(curPos.x + movement.x < BattleManager.m_instance.GetGrid().GetCols() - 1 && curPos.x + movement.x >= 0 && curPos.y + movement.y < BattleManager.m_instance.GetGrid().GetRows() - 1 && curPos.y + movement.y >= 0)
        {
            if(BattleManager.m_instance.GetGrid().GetTile(curPos + movement).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + movement).IsVacant())
            {
                curPos += movement;
                transform.position = BattleManager.m_instance.GetGrid().GetTile(curPos).transform.position + spriteOffset;
                BattleManager.m_instance.GetGrid().GetTile(curPos).SetOccupyingObject(this.gameObject);
            }
        }

        m_orderScript.SetRenderOrder(-spriteOffset.y);
    }

    public void ShiftX(float x)
    {
        transform.position += new Vector3(x,0.0f,0.0f);
    }

    public void ShiftY(float y)
    {
        transform.position += new Vector3(0.0f, y, 0.0f);
    }

    public void StopShooting()
    {
        m_anim.SetBool("IsShooting", false);
    }

    public void Fire()
    {
        Tile currTile;

        for (int i = (int)curPos.x -1; i < BattleManager.m_instance.GetGrid().GetCols(); i--)
        {
            currTile = BattleManager.m_instance.GetGrid().GetTile(new Vector2(i, curPos.y));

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
        }
    }
    public void StopFlashing()
    {
        m_anim.SetBool("IsFlashing", false);
        m_anim.SetBool("IsShooting", true);
    }

}
