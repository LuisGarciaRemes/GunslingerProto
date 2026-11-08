using UnityEngine;

public class BattleManager : MonoBehaviour
{
    public static BattleManager m_instance;
    [SerializeField] private BattleGrid m_grid;
    [SerializeField] private Player m_player;
    [SerializeField] private Camera m_camera;

    private void Awake()
    {
        m_instance = this;
        if (m_grid == null)
        {
            m_grid = BattleGrid.Instance;
        }

        m_camera.transform.position = m_grid.Level.CameraPosition;
        m_camera.transform.eulerAngles = m_grid.Level.CameraRotation;
        m_camera.fieldOfView = m_grid.Level.FieldOfView;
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

    public BattleLayout GetLayout()
    {
        return m_grid.Level.Layout;
    }
}
