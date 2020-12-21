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

    bool test = true;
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
            Destroy(this.gameObject);
        }

        if(Random.Range(0,101) >= 99)
        {
            //Move();
            if(!m_anim.GetBool("IsShooting") && test)
            {
                m_anim.SetBool("IsShooting", true);
                test = false;
            }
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
}
