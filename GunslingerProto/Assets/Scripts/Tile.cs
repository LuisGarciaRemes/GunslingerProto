using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
   [SerializeField] private bool m_isVacant = true;
   [SerializeField] private bool m_isFriendly = true;
   [SerializeField] private GameObject m_occupyingObject;
    // Start is called before the first frame update

    private void Start()
    {
        if(m_occupyingObject)
        {
            m_isVacant = false;
        }
    }

    public bool IsVacant()
    {
        return m_isVacant;
    }

    public bool IsFriendly()
    {
        return m_isFriendly;
    }

    public void SetOccupyingObject(GameObject i_object)
    {
        m_occupyingObject = i_object;
        if (i_object)
        {
            m_isVacant = false;
        }
        else
        {
            m_isVacant = true;
        }
    }

    public GameObject GetOccupyingObject()
    {
        return m_occupyingObject;
    }

}
