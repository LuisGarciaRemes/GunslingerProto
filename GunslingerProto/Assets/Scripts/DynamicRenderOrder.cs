using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamicRenderOrder : MonoBehaviour
{
    public void SetRenderOrder(float m_yOffset)
    {
        GetComponent<SpriteRenderer>().sortingOrder = (int) ((transform.position.y + m_yOffset )* -10);
    }
}
