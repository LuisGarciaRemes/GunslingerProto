using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Vector2 m_curPos;
    [SerializeField] private Vector2 m_pendingPos;
    [SerializeField] private Vector3 m_playerOffset;
    [SerializeField] private Vector3 m_flippedPlayerOffset;
    [SerializeField] private float m_moveDelay = 0.5f;
    [SerializeField] private float m_fireRate = 0.5f;
    private float m_moveTimer = 0.0f;
    private float m_fireTimer = 0.0f;
    private bool m_canMove = true;
    private bool m_canFire = true;
    private Animator m_anim;
    private Vector3 m_pendingMovement;
    private Vector3 m_currOffset;
    [SerializeField] private HealthBar m_healthBar;
    private DynamicRenderOrder m_orderScript;
    [SerializeField] private GameObject dynamite;

    // Start is called before the first frame update
    void Start()
    {
        m_anim = GetComponent<Animator>();
        m_currOffset = m_playerOffset;
        m_orderScript = GetComponent<DynamicRenderOrder>();
        m_orderScript.SetRenderOrder(-m_currOffset.y);
        m_healthBar.Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMovement();
        UpdateFire();
        CheckSwitchSides();
        UpdateThrowDynamite();
    }

    private void UpdateThrowDynamite()
    {
        if (Input.GetKeyDown(KeyCode.Q))
        {
           GameObject temp = Instantiate(dynamite, BattleManager.m_instance.GetGrid().GetTile(m_curPos).transform.position, new Quaternion());

            Vector2 tempVec;
            tempVec.x = 3;
            tempVec.y = 0;

            if(m_currOffset == m_flippedPlayerOffset)
            {
                temp.GetComponent<DynamiteStick>().flipdirection();
                tempVec.x = -3;
            }

            temp.GetComponent<DynamiteStick>().SetDamagePos(m_curPos + tempVec);
        }
    }

    public void UpdateFire()
    {
        if (m_canFire)
        {
            if (Input.GetKeyDown(KeyCode.Space))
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
        if (m_canMove && !m_anim.GetBool("shouldFire"))
        {
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            {
                if (m_curPos.y < BattleManager.m_instance.GetGrid().GetRows() - 1)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(m_curPos + new Vector2(0, 1)).IsVacant())
                    {
                        m_anim.SetBool("shouldMove", true);
                        m_pendingPos = new Vector2(0, 1);
                        m_pendingMovement = BattleManager.m_instance.GetGrid().GetTile(m_curPos + m_pendingPos).transform.position + m_currOffset;
                        m_canMove = false;
                        MovePlayer();
                        StopMoveAnim();
                    }
                }
            }
            else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            {
                if (m_curPos.y > 0)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(m_curPos + new Vector2(0, -1)).IsVacant())
                    {
                        m_anim.SetBool("shouldMove", true);
                        m_pendingPos = new Vector2(0, -1);
                        m_pendingMovement = BattleManager.m_instance.GetGrid().GetTile(m_curPos + m_pendingPos).transform.position + m_currOffset;
                        m_canMove = false;
                        MovePlayer();
                        StopMoveAnim();
                    }
                }
            }
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                if (m_curPos.x > 0)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(m_curPos + new Vector2(-1, 0)).IsVacant())
                    {
                        m_anim.SetBool("shouldMove", true);
                        m_pendingPos = new Vector2(-1, 0);
                        m_pendingMovement = BattleManager.m_instance.GetGrid().GetTile(m_curPos + m_pendingPos).transform.position + m_currOffset;
                        m_canMove = false;
                        MovePlayer();
                        StopMoveAnim();
                    }
                }
            }
            else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                if (m_curPos.x < BattleManager.m_instance.GetGrid().GetCols() - 1)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(m_curPos + new Vector2(1, 0)).IsVacant())
                    {
                        m_anim.SetBool("shouldMove", true);
                        m_pendingPos = new Vector2(1, 0);
                        m_pendingMovement = BattleManager.m_instance.GetGrid().GetTile(m_curPos + m_pendingPos).transform.position + m_currOffset;
                        m_canMove = false;
                        MovePlayer();
                        StopMoveAnim();
                    }
                }
            }
        }
        else
        {
            if (m_moveTimer >= m_moveDelay)
            {
                m_canMove = true;
                m_moveTimer = 0.0f;
            }
            else
            {
                m_moveTimer += Time.deltaTime;
            }
        }
    }

    public void CheckSwitchSides()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && !m_anim.GetBool("shouldFire"))
        {
            if(GetComponent<SpriteRenderer>().flipX)
            {
                GetComponent<SpriteRenderer>().flipX = false;
                m_currOffset = m_playerOffset;             
            }
            else
            {
                GetComponent<SpriteRenderer>().flipX = true;
                m_currOffset = m_flippedPlayerOffset;
            }

            transform.position = BattleManager.m_instance.GetGrid().GetTile(m_curPos).transform.position + m_currOffset;
        }
    }

    public void StopFireAnim()
    {
        m_anim.SetBool("shouldFire", false);
        m_canMove = false;
    }

    public void StopMoveAnim()
    {
        m_anim.SetBool("shouldMove", false);
    }

    public void MovePlayer()
    {
        BattleManager.m_instance.GetGrid().GetTile(m_curPos).SetOccupyingObject(null);
        transform.position = m_pendingMovement;
        m_curPos += m_pendingPos;
        BattleManager.m_instance.GetGrid().GetTile(m_curPos).SetOccupyingObject(this.gameObject);
        m_pendingMovement = Vector3.zero;
        m_pendingPos = Vector2.zero;
        m_orderScript.SetRenderOrder(-m_currOffset.y);
    }

    public void FireBulltet()
    {
        MusicManager.m_instance.PlaySingleRifle();
        int direction = 0;

        if(m_currOffset == m_flippedPlayerOffset)
        {
            direction = -1;
        }
        else
        {
            direction = 1;
        }

        Tile currTile;

        for (int i = (int) m_curPos.x + direction; i < BattleManager.m_instance.GetGrid().GetCols();)
        {
            currTile = BattleManager.m_instance.GetGrid().GetTile(new Vector2(i, m_curPos.y));

            if(!currTile)
            {
                break;
            }

            if(currTile.GetOccupyingObject())
            {
               if(currTile.GetOccupyingObject().GetComponent<HealthBar>())
                {
                    currTile.GetOccupyingObject().GetComponent<HealthBar>().ModifyHealth(-1.0f);
                }

                break;
            }

            i += direction;
        }
    }

    public Vector2 GetPosition()
    {
        return m_curPos;
    }
}
