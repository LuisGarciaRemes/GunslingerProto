using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private Vector2 curPos;
    [SerializeField] private Vector2 pendingPos;
    [SerializeField] private Vector3 playerOffset;
    [SerializeField] private Vector3 flippedPlayerOffset;
    [SerializeField] private float m_moveDelay = 0.5f;
    [SerializeField] private float m_fireRate = 0.5f;
    private float moveTimer = 0.0f;
    private float fireTimer = 0.0f;
    private bool canMove = true;
    private bool canFire = true;
    private Animator m_anim;
    private Vector3 pendingMovement;
    private Vector3 currOffset;
    [SerializeField] private HealthBar m_healthBar;
    private DynamicRenderOrder m_orderScript;

    // Start is called before the first frame update
    void Start()
    {
        m_anim = GetComponent<Animator>();
        currOffset = playerOffset;
        m_orderScript = GetComponent<DynamicRenderOrder>();
        m_orderScript.SetRenderOrder(-currOffset.y);
        m_healthBar.Initialize();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateMovement();
        UpdateFire();
        CheckSwitchSides();
    }

    public void UpdateFire()
    {
        if (canFire)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                canFire = false;
                m_anim.SetBool("shouldFire", true);
            }
        }
        else
        {
            if (fireTimer >= m_fireRate)
            {
                canFire = true;
                fireTimer = 0.0f;
            }
            else
            {
                fireTimer += Time.deltaTime;
            }
        }
    }

    public void UpdateMovement()
    {
        if (canMove)
        {
            if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
            {
                if (curPos.y < BattleManager.m_instance.GetGrid().GetRows() - 1)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(0, 1)).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(0, 1)).IsVacant())
                    {
                        m_anim.SetBool("shouldMove", true);
                        pendingPos = new Vector2(0, 1);
                        pendingMovement = BattleManager.m_instance.GetGrid().GetTile(curPos + pendingPos).transform.position + currOffset;
                        canMove = false;
                        MovePlayer();
                        StopMoveAnim();
                    }
                }
            }
            else if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
            {
                if (curPos.y > 0)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(0, -1)).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(0, -1)).IsVacant())
                    {
                        m_anim.SetBool("shouldMove", true);
                        pendingPos = new Vector2(0, -1);
                        pendingMovement = BattleManager.m_instance.GetGrid().GetTile(curPos + pendingPos).transform.position + currOffset;
                        canMove = false;
                        MovePlayer();
                        StopMoveAnim();
                    }
                }
            }
            else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
            {
                if (curPos.x > 0)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(-1, 0)).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(-1, 0)).IsVacant())
                    {
                        m_anim.SetBool("shouldMove", true);
                        pendingPos = new Vector2(-1, 0);
                        pendingMovement = BattleManager.m_instance.GetGrid().GetTile(curPos + pendingPos).transform.position + currOffset;
                        canMove = false;
                        MovePlayer();
                        StopMoveAnim();
                    }
                }
            }
            else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
            {
                if (curPos.x < BattleManager.m_instance.GetGrid().GetCols() - 1)
                {
                    if (BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(1, 0)).IsFriendly() && BattleManager.m_instance.GetGrid().GetTile(curPos + new Vector2(1, 0)).IsVacant())
                    {
                        m_anim.SetBool("shouldMove", true);
                        pendingPos = new Vector2(1, 0);
                        pendingMovement = BattleManager.m_instance.GetGrid().GetTile(curPos + pendingPos).transform.position + currOffset;
                        canMove = false;
                        MovePlayer();
                        StopMoveAnim();
                    }
                }
            }
        }
        else
        {
            if (moveTimer >= m_moveDelay)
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

    public void CheckSwitchSides()
    {
        if (Input.GetKeyDown(KeyCode.Tab) && !m_anim.GetBool("shouldFire"))
        {
            if(GetComponent<SpriteRenderer>().flipX)
            {
                GetComponent<SpriteRenderer>().flipX = false;
                currOffset = playerOffset;             
            }
            else
            {
                GetComponent<SpriteRenderer>().flipX = true;
                currOffset = flippedPlayerOffset;
            }

            transform.position = BattleManager.m_instance.GetGrid().GetTile(curPos).transform.position + currOffset;
        }
    }

    public void StopFireAnim()
    {
        m_anim.SetBool("shouldFire", false);
    }

    public void StopMoveAnim()
    {
        m_anim.SetBool("shouldMove", false);
    }

    public void MovePlayer()
    {
        BattleManager.m_instance.GetGrid().GetTile(curPos).SetOccupyingObject(null);
        transform.position = pendingMovement;
        curPos += pendingPos;
        BattleManager.m_instance.GetGrid().GetTile(curPos).SetOccupyingObject(this.gameObject);
        pendingMovement = Vector3.zero;
        pendingPos = Vector2.zero;
        m_orderScript.SetRenderOrder(-currOffset.y);
    }

    public void FireBulltet()
    {
        int direction = 0;

        if(currOffset == flippedPlayerOffset)
        {
            direction = -1;
        }
        else
        {
            direction = 1;
        }

        Tile currTile;

        for (int i = (int) curPos.x + direction; i < BattleManager.m_instance.GetGrid().GetCols();)
        {
            currTile = BattleManager.m_instance.GetGrid().GetTile(new Vector2(i, curPos.y));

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
        return curPos;
    }
}
