using UnityEngine;

public class Planet : ShipInteractable
{
    [SerializeField] private Transform m_ApproachFulcrum;
    private bool m_InAtmosphere = false;
    private Vector3 m_OGPos;
    private Quaternion m_OGRot;
    private CameraAction m_CurrAction = CameraAction.Steady;

    private enum CameraAction {Steady,ZoomIn, ZoomOut };

    private void Awake()
    {
        m_OnUpdate += OnUpdate;
        m_OGPos = Camera.main.transform.position;
        m_OGRot = Camera.main.transform.rotation;
    }

    protected override void OnSpacePressed()
    {
        if (m_CurrAction == CameraAction.Steady && !m_InAtmosphere)
        {
            m_CurrAction = CameraAction.ZoomIn;
            Debug.Log("[Planet] Approaching planet");
        }
    }

    protected override void OnBackspacePressed()
    {
        if (m_CurrAction == CameraAction.Steady && m_InAtmosphere)
        {
            m_CurrAction = CameraAction.ZoomOut;
            Debug.Log("[Planet] Leaving planet");
        }
    }

    private float m_Timer = 0;
    private float m_TotalTime = 2f;
    private void OnUpdate()
    {
        if (m_CurrAction == CameraAction.ZoomIn)
        {
            m_Timer += Time.deltaTime;
            Camera.main.transform.position = Vector3.Slerp(m_OGPos,m_ApproachFulcrum.position,m_Timer/m_TotalTime);
            Camera.main.transform.LookAt(transform);

            if (m_Timer >= m_TotalTime)
            {
                Debug.Log("[Planet] Entering atmosphere");
                m_CurrAction = CameraAction.Steady;
                m_InAtmosphere = true;
                m_Timer = 0;
                PlayerShip.ship.disableMovement = true;
            }
        }
        
        if (m_CurrAction == CameraAction.ZoomOut)
        {
            m_Timer += Time.deltaTime;
            Camera.main.transform.position = Vector3.Slerp(m_ApproachFulcrum.position,m_OGPos,m_Timer/m_TotalTime);
            Camera.main.transform.LookAt(transform);

            if (m_Timer >= m_TotalTime)
            {
                Debug.Log("[Planet] Exiting atmosphere");
                m_OGRot = Camera.main.transform.rotation;
                m_InAtmosphere = false;
                m_CurrAction = CameraAction.Steady;
                m_Timer = 0;
                PlayerShip.ship.disableMovement = false;
            }
        }
    }
}
