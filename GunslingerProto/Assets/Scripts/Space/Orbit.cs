using System;
using UnityEngine;

public class Orbit : MonoBehaviour
{
    [SerializeField] private float m_XSpread;

    [SerializeField] private float m_ZSpread;

    [SerializeField] private float m_YOffset;

    [SerializeField] private Transform m_CenterPoint;
    public Vector3 centerPoint => m_CenterPoint.position;

    [SerializeField] private float m_RotSpeed;

    [SerializeField] private bool m_RotateClockWise;
    [SerializeField] private LineRenderer m_OrbitRenderer;
    [SerializeField] private DrawMode m_DrawMode = DrawMode.OnStart;

    private enum DrawMode
    {
        OnStart,OnUpdate,None
    }

    private float m_Timer = 0f;

    private bool m_Pause = false;

    private void Start()
    {
        //Set Linerender parent to star system
        m_OrbitRenderer.startWidth = .1f;
        m_OrbitRenderer.endWidth = .1f;
        m_OrbitRenderer.transform.SetParent(m_CenterPoint.transform.parent);
        m_OrbitRenderer.transform.position = m_CenterPoint.position;
        if(m_DrawMode == DrawMode.OnStart)
            DrawOrbit(100,m_XSpread,m_ZSpread);
    }

    // Update is called once per frame
    void Update()
    {
        if (!m_Pause)
        {
            m_Timer += Time.deltaTime * m_RotSpeed;
            OrbitAround();
            if(m_DrawMode == DrawMode.OnUpdate)
                DrawOrbit(100,m_XSpread,m_ZSpread);
        }
    }

    private void OrbitAround()
    {
        if (m_RotateClockWise)
        {
            float x = -Mathf.Cos(m_Timer) * m_XSpread;
            float z = Mathf.Sin(m_Timer) * m_ZSpread;
            Vector3 pos = new Vector3(x,m_YOffset,z);
            transform.position = pos + m_CenterPoint.position;
        }
        else
        {
            float x = Mathf.Cos(m_Timer) * m_XSpread;
            float z = Mathf.Sin(m_Timer) * m_ZSpread;
            Vector3 pos = new Vector3(x,m_YOffset,z);
            transform.position = pos + m_CenterPoint.position;
        }
    }

    public void PauseOrbit(bool inPause)
    {
        m_Pause = inPause;
        m_OrbitRenderer.enabled = !inPause;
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
            
            m_OrbitRenderer.SetPosition(currStep,currPos+ m_CenterPoint.position);
        }
    }
}
