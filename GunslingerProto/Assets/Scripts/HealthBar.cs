using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HealthBar : MonoBehaviour
{
    [SerializeField] private GameObject HealthBarFill;
    [SerializeField] private float m_maxHealth = 0;
    [SerializeField] private float m_currHealth = 0;
    [SerializeField] private bool m_isDead = false;

    public void ModifyHealth(float i_value)
    {
        m_currHealth += i_value;

        if(m_currHealth > m_maxHealth)
        {
            m_currHealth = m_maxHealth;
        }
        else if(m_currHealth <= 0)
        {
            m_currHealth = 0;
            m_isDead = true;
        }

        HealthBarFill.transform.localScale = new Vector2((m_currHealth / m_maxHealth), 1.0f);
    }

    public bool IsDead()
    {
        return m_isDead;
    }

    public void SetIsDead(bool i_bool)
    {
        m_isDead = i_bool;
    }

    public void SetMaxHealth(float i_value)
    {
        m_maxHealth = i_value;
    }

    public float GetMaxHealth()
    {
        return m_maxHealth;
    }

    public void Initialize(float i_max)
    {
        m_maxHealth = i_max;
        m_currHealth = i_max;
        ModifyHealth(0.0f);
    }
}
