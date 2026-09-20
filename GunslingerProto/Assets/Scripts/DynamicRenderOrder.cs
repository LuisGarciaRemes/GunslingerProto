using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicRenderOrder : MonoBehaviour
{
    [SerializeField] private bool m_3D = false;
    private SpriteRenderer m_Rendered;
    public void SetRenderOrder(float inYOffset, float inZOffset)
    {
        if (m_Rendered == null)
        {
            m_Rendered = GetComponent<SpriteRenderer>();
        }

        if (m_Rendered)
        {
            if (m_3D)
            {
                m_Rendered.sortingOrder = (int)((transform.position.z + inZOffset) * -10);
            }
            else
            {
                m_Rendered.sortingOrder = (int)((transform.position.y + inYOffset) * -10);
            }
        }
    }

    private void Start()
    {
        m_Rendered = GetComponent<SpriteRenderer>();
    }
}
