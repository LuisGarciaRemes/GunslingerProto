using System;
using UnityEngine;

public class Planet : ShipInteractable
{
    [SerializeField] private Orbit m_Orbit;
    [SerializeField] private float m_ApproachDistance = 2f;
    [SerializeField] private float m_RotateSpeed = 2f;
    public Orbit orbit => m_Orbit;
    private bool m_InAtmosphere = false;
    private ShipStatus m_ShipStatus = ShipStatus.Orbiting;
    public Action OnEnterAtmosphere;
    public Action OnEnterSpace;

    private void Awake()
    {
        m_OnUpdate += OnUpdate;
    }

    protected override void OnSpacePressed()
    {
        if (m_ShipStatus == ShipStatus.Orbiting && !m_InAtmosphere)
        {
            m_ShipStatus = ShipStatus.Approaching;
            //Start looking at planet
            CameraController.I.lookAtTransform = transform;
            //Stop following player
            CameraController.I.currMode = CameraController.MovementMode.Follow;

            //Tell player its orbiting
            PlayerShip.ship.currInputMode = PlayerShip.InputMode.Orbiting;
            if (OnEnterAtmosphere != null)
            {
                OnEnterAtmosphere.Invoke();
            }
            Debug.Log("[Planet] Approaching planet");
        }
    }

    protected override void OnBackspacePressed()
    {
        if (m_ShipStatus == ShipStatus.Orbiting && m_InAtmosphere)
        {
            m_ShipStatus = ShipStatus.Departing;
            Debug.Log("[Planet] Leaving planet");
        }
    }

    private float m_Timer = 0;
    private float m_TotalTime = 2f;
    private void OnUpdate()
    {
        Vector3 approachVector = ((transform.position - orbit.centerPoint).normalized * m_ApproachDistance) + transform.position;
        
        if (m_ShipStatus == ShipStatus.Approaching)
        {
            m_Timer += Time.deltaTime;
            CameraController.I.followPos = Vector3.Slerp(CameraController.I.ogPosition,approachVector,m_Timer/m_TotalTime);
            
            if (m_Timer >= m_TotalTime)
            {
                Debug.Log("[Planet] Entering atmosphere");
                m_ShipStatus = ShipStatus.Orbiting;
                m_InAtmosphere = true;
                m_Timer = 0;
            }
        }
        
        if (m_ShipStatus == ShipStatus.Departing)
        {
            m_Timer += Time.deltaTime;
            CameraController.I.followPos  = Vector3.Slerp(approachVector,CameraController.I.ogPosition,m_Timer/m_TotalTime);

            if (m_Timer >= m_TotalTime)
            {
                //Look at ship again
                CameraController.I.lookAtTransform = PlayerShip.ship.transform;
                //Start following player again
                CameraController.I.currMode = CameraController.MovementMode.Static;
                Debug.Log("[Planet] Exiting atmosphere");
                m_InAtmosphere = false;
                m_ShipStatus = ShipStatus.Orbiting;
                m_Timer = 0;
                //Let player pilot ship again
                PlayerShip.ship.currInputMode = PlayerShip.InputMode.Piloting;
                
                if (OnEnterSpace != null)
                {
                    OnEnterSpace.Invoke();
                }
            }
        }
        
        //Movement
        
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(Vector3.up,m_RotateSpeed );
        }

        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(Vector3.up,-m_RotateSpeed );
        }
    }
}
