using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RobotEnemy : MonoBehaviour
{
    // Start is called before the first frame update

    [SerializeField] private HealthBar m_healthBar;
    void Start()
    {
        m_healthBar.Initialize(10.0f);
    }

    // Update is called once per frame
    void Update()
    {
        if(m_healthBar.IsDead())
        {
            Destroy(this.gameObject);
        }
    }
}
