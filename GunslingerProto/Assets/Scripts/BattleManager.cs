using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager m_instance;
    [SerializeField] private BattleGrid m_grid;
    [SerializeField] private Player m_player;

    private void Awake()
    {
        m_instance = this;
        if (m_grid == null)
        {
            m_grid = BattleGrid.Instance;
        }
    }

    private void OnDestroy()
    {
        if (m_instance == this)
        {
            m_instance = null;
        }
    }

    public BattleGrid GetGrid()
    {
        return m_grid != null ? m_grid : BattleGrid.Instance;
    }

    public Player GetPlayer()
    {
        return m_player;
    }
}
