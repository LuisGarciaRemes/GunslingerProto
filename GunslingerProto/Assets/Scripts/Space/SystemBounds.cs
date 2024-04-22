using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SystemBounds : MonoBehaviour
{
    [SerializeField] private SphereCollider m_Collider;
    [SerializeField] private LineRenderer m_OrbitRenderer;
    [SerializeField] private float m_ExitDelay = 1f;
    private bool m_IsInside = true;
    private float m_Timer = 0f;
    private void Awake()
    {
        m_OrbitRenderer.startWidth = .1f;
        m_OrbitRenderer.endWidth = .1f;
        float xSpread = transform.localScale.x * m_Collider.radius;
        float zSpread = transform.localScale.z * m_Collider.radius; 
        DrawOrbit(100,xSpread,zSpread);
    }

    private void Update()
    {
        if (!m_IsInside)
        {
            if (m_Timer >= m_ExitDelay)
            {
                //To do -> load next level
            }
            else
            {
                m_Timer += Time.deltaTime;
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Exiting system");
        m_IsInside = false;
        m_Timer = 0f;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Entering system");
        m_IsInside = true;
    }
    
    private void DrawOrbit(int inSteps, float xRadius,float zRadius)
    {
        m_OrbitRenderer.positionCount = inSteps;
        for (int currStep = 0; currStep < inSteps; currStep++)
        {
            float circumferenceProg = ((float)currStep) / inSteps;
            float currRadiant = circumferenceProg * 2 * Mathf.PI;
            float xScaled = Mathf.Cos(currRadiant);
            float zScaled = Mathf.Sin(currRadiant);
            float x = xScaled * xRadius;
            float z = zScaled * zRadius;

            Vector3 currPos = new Vector3(x,0,z);
            
            m_OrbitRenderer.SetPosition(currStep,currPos);
        }
    }
    
    public void DisableUI(bool inPause)
    {
        m_OrbitRenderer.enabled = !inPause;
    }
}
