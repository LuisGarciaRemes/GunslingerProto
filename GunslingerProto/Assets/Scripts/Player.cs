using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Vector2 curPos;
    [SerializeField] private Vector3 playerOffset;
    [SerializeField] private float m_moveDelay = 0.5f;
    private float moveTimer = 0.0f;
    private bool canMove = true;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (canMove)
        {
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            {
                if (curPos.y < BattleManager.m_instance.GetGrid().GetRows() - 1)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(0, 1)).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(0, 1)).IsVacant())
                    {
                        BattleManager.m_instance.GetGrid().GetTile(curPos).SetVacant(true);
                        curPos += new Vector2(0, 1);
                        transform.position = BattleManager.m_instance.GetGrid().GetTile(curPos).transform.position + playerOffset;
                        BattleManager.m_instance.GetGrid().GetTile(curPos).SetVacant(false);
                        canMove = false;
                    }
                }
            }
            else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            {
                if (curPos.y > 0)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(0, -1)).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(0, -1)).IsVacant())
                    {
                        BattleManager.m_instance.GetGrid().GetTile(curPos).SetVacant(true);
                        curPos += new Vector2(0, -1);
                        transform.position = BattleManager.m_instance.GetGrid().GetTile(curPos).transform.position + playerOffset;
                        BattleManager.m_instance.GetGrid().GetTile(curPos).SetVacant(false);
                        canMove = false;
                    }
                }
            }
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                if (curPos.x > 0)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(-1, 0)).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(-1, 0)).IsVacant())
                    {
                        BattleManager.m_instance.GetGrid().GetTile(curPos).SetVacant(true);
                        curPos += new Vector2(-1, 0);
                        transform.position = BattleManager.m_instance.GetGrid().GetTile(curPos).transform.position + playerOffset;
                        BattleManager.m_instance.GetGrid().GetTile(curPos).SetVacant(false);
                        canMove = false;
                    }
                }
            }
            else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                if (curPos.x < BattleManager.m_instance.GetGrid().GetCols() - 1)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(1, 0)).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(1, 0)).IsVacant())
                    {
                        BattleManager.m_instance.GetGrid().GetTile(curPos).SetVacant(true);
                        curPos += new Vector2(1, 0);
                        transform.position = BattleManager.m_instance.GetGrid().GetTile(curPos).transform.position + playerOffset;
                        BattleManager.m_instance.GetGrid().GetTile(curPos).SetVacant(false);
                        canMove = false;
                    }
                }
            }
        }
        else
        {
            if(moveTimer >= m_moveDelay)
            {
                canMove = true;
                moveTimer = 0.0f;
            }
            else
            {
                moveTimer += Time.deltaTime;
            }
        }
    }
}
