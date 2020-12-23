using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager m_instance;
    [SerializeField] private BattleGrid m_grid;
    [SerializeField] private Player m_player;

    private void Awake()
    {
        if (m_instance == null)
        {
            m_instance = this;
        }
        DontDestroyOnLoad(gameObject);
    }

    public BattleGrid GetGrid()
    {
        return m_grid;
    }

    public Player GetPlayer()
    {
        return m_player;
    }
}
