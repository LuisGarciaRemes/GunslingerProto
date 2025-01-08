using System;
using System.Collections.Generic;
using UnityEngine;

public class Planet : ShipInteractable
{
    [SerializeField] private Orbit m_Orbit;
    [SerializeField] private float m_ApproachDistance = 2f;
    [SerializeField] private float m_RotateSpeed = 2f;
    [SerializeField] private List<Satelite> m_Satelites = new List<Satelite>();
    [SerializeField] private Transform m_TransitLookAt;
    public List<Satelite> satelites => m_Satelites;
    public Orbit orbit => m_Orbit;
    private bool m_InAtmosphere = false;
    private ShipStatus m_ShipStatus = ShipStatus.Orbiting;
    public Action OnEnterAtmosphere;
    public Action OnEnterSpace;
    private int currOrbitingBody = 0;
    private int prevOrbitingBody = 0;
    private Vector3 m_ScannerOGPos = new Vector3(0f,0f,1f);
    private float m_ScannerExtent;

    private void Awake()
    {
        currOrbitingBody = m_Satelites.Count;
        prevOrbitingBody = m_Satelites.Count;
        m_OnUpdate += OnUpdate;
        m_ScannerExtent = GetComponent<Renderer>().bounds.size.y/2f;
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
            currOrbitingBody = m_Satelites.Count;
            prevOrbitingBody = m_Satelites.Count;
            m_ShipStatus = ShipStatus.Departing;
            Debug.Log("[Planet] Leaving planet");
        }
    }

    private float m_Timer = 0;
    private float m_ApproachTime = 2f;
    private float m_InterSystemApproachTime = 1f;
    private void OnUpdate()
    {
        Vector3 approachVector = ((transform.position - orbit.centerPoint).normalized * m_ApproachDistance) + transform.position;
        
        if (m_ShipStatus == ShipStatus.Approaching)
        {
            m_Timer += Time.deltaTime;
            CameraController.I.followPos = Vector3.Slerp(CameraController.I.ogPosition,approachVector,m_Timer/m_ApproachTime);
            
            if (m_Timer >= m_ApproachTime)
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
            CameraController.I.followPos  = Vector3.Slerp(approachVector,CameraController.I.ogPosition,m_Timer/m_ApproachTime);

            if (m_Timer >= m_ApproachTime)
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

        if (m_ShipStatus == ShipStatus.InterSystem)
        {
            Vector3 prevApproach, newApproach;
            Vector3 prevLookAt,newLookAt;
            if (prevOrbitingBody >= m_Satelites.Count)
            {
                prevApproach = approachVector;
                prevLookAt = transform.position;
            }
            else
            {
                prevApproach = ((m_Satelites[prevOrbitingBody].transform.position - orbit.centerPoint).normalized * m_Satelites[prevOrbitingBody].approachDistance) + m_Satelites[prevOrbitingBody].transform.position;
                prevLookAt = m_Satelites[prevOrbitingBody].transform.position;
            }
            
            if (currOrbitingBody >= m_Satelites.Count)
            {
                newApproach = approachVector;
                newLookAt = transform.position;
            }
            else
            {
                newApproach = ((m_Satelites[currOrbitingBody].transform.position - orbit.centerPoint).normalized * m_Satelites[currOrbitingBody].approachDistance) + m_Satelites[currOrbitingBody].transform.position;
                newLookAt = m_Satelites[currOrbitingBody].transform.position;
            }
            
            m_Timer += Time.deltaTime;
            CameraController.I.followPos  = Vector3.Slerp(prevApproach,newApproach,m_Timer/m_InterSystemApproachTime);
            m_TransitLookAt.position = Vector3.Slerp(prevLookAt,newLookAt,m_Timer/m_InterSystemApproachTime);
            CameraController.I.lookAtTransform = m_TransitLookAt;

            if (m_Timer >= m_InterSystemApproachTime)
            {
                m_ShipStatus = ShipStatus.Orbiting;
                m_Timer = 0;
            }
        }
        
        //Movement
        if (m_ShipStatus == ShipStatus.Orbiting && m_InAtmosphere)
        {
            //Set scanner UI on
            CameraController.I.scannerDecal.gameObject.SetActive(true);
            Transform rotTrans = currOrbitingBody >= m_Satelites.Count ? transform : m_Satelites[currOrbitingBody].transform;
            
            //Rotate planet
            if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
            {
                rotTrans.Rotate(Vector3.up,m_RotateSpeed );
            }

            if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
            {
                rotTrans.Rotate(Vector3.up,-m_RotateSpeed );
            }
            //Move scanner
            if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
            {
                MoveScannerUp(.0025f);
            }

            if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
            {
                MoveScannerDown(.0025f);
            }
            
            if (Input.GetKey(KeyCode.E))
            {
                prevOrbitingBody = currOrbitingBody;
                currOrbitingBody++;
                if (currOrbitingBody > m_Satelites.Count)
                {
                    currOrbitingBody = 0;
                }

                if (currOrbitingBody >= m_Satelites.Count)
                {
                    m_ScannerExtent = GetComponent<Renderer>().bounds.size.y/2f;
                }
                else
                {
                    m_ScannerExtent = m_Satelites[currOrbitingBody].GetComponent<Renderer>().bounds.size.y/2f;
                }
                
                m_ShipStatus = ShipStatus.InterSystem;
            }

            if (Input.GetKey(KeyCode.Q))
            {
                prevOrbitingBody = currOrbitingBody;
                currOrbitingBody--;
                if (currOrbitingBody < 0)
                {
                    currOrbitingBody = m_Satelites.Count;
                }
                
                if (currOrbitingBody >= m_Satelites.Count)
                {
                    m_ScannerExtent = GetComponent<Renderer>().bounds.size.y/2f;
                }
                else
                {
                    m_ScannerExtent = m_Satelites[currOrbitingBody].GetComponent<Renderer>().bounds.size.y/2f;
                }
                
                m_ShipStatus = ShipStatus.InterSystem;
            }
        }
        else
        {
            //Set scanner UI off
            CameraController.I.scannerDecal.gameObject.SetActive(false);
            CameraController.I.scannerDecal.transform.localPosition = m_ScannerOGPos;
        }
    }

    private void MoveScannerDown(float inAmount)
    {
        if(CameraController.I.scannerDecal.transform.localPosition.y > -m_ScannerExtent)
            CameraController.I.scannerDecal.transform.localPosition -= Vector3.up*inAmount;
    }
    
    private void MoveScannerUp(float inAmount)
    {
        if(CameraController.I.scannerDecal.transform.localPosition.y < m_ScannerExtent)
            CameraController.I.scannerDecal.transform.localPosition += Vector3.up*inAmount;
    }
}
