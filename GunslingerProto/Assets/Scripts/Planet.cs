using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class Planet : ShipInteractable
{
    [SerializeField] private Transform m_ApproachFulcrum;
    private Coroutine m_ZoomRoutine = null;
    private bool m_InAtmosphere = false;
    
    IEnumerator ZoomInRoutine()
    {
        Debug.Log("[Planet] Approaching planet");
        yield return new WaitForSeconds(2f);
        m_InAtmosphere = true;
        Debug.Log("[Planet] Entering atmosphere");
        m_ZoomRoutine = null;
    }

    protected override void OnSpacePressed()
    {
        if (m_ZoomRoutine == null)
        {
            m_ZoomRoutine = StartCoroutine(ZoomInRoutine());
        }
    }

    protected override void OnBackspacePressed()
    {
        base.OnBackspacePressed();
    }
}
