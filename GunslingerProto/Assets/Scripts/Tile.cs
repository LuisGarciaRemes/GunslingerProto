using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tile : MonoBehaviour
{
   [SerializeField] private bool m_isVacant = true;
   [SerializeField] private bool m_isFriendly = true;
    // Start is called before the first frame update
  
  public bool IsVacant()
    {
        return m_isVacant;
    }

    public bool IsFriendly()
    {
        return m_isFriendly;
    }

    public void SetVacant(bool i_bool)
    {
        m_isVacant = i_bool;
    }
}
