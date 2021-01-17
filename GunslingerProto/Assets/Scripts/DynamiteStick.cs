using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DynamiteStick : MonoBehaviour
{

    [SerializeField] private Vector2 m_velocity = new Vector2 (1.0f,13.5f);
    private float m_time = 0.10f;
    private Vector2 m_initPos;
    [SerializeField] private float m_gravity = -9;
    bool m_check = false;
    [SerializeField] private float m_rotSpeed = 5;
    [SerializeField] private GameObject m_explosion;
    private Vector2 m_damagePos = new Vector2();
    [SerializeField] private Vector3 m_explosionscale;
    [SerializeField] private Vector2 m_damageDim;
    [SerializeField] private int m_dmg = 5;

    // Start is called before the first frame update
    void Start()
    {
        m_initPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!m_check || (m_check && transform.position.y >= m_initPos.y))
        {
            m_time += Time.deltaTime;
            Vector2 newPos;
            newPos.x = m_initPos.x + (m_velocity.x * m_time);
            newPos.y = m_initPos.y + (m_velocity.y * m_time) + (.5f * m_gravity * (m_time * m_time));
            transform.position = newPos;
            if(!m_check)
            {
                m_check = true;
                transform.GetComponent<SpriteRenderer>().enabled = true;
            }

            transform.Rotate(new Vector3(0.0f,0.0f,m_rotSpeed));
        }
        else
        {
            GameObject temp = Instantiate(m_explosion, transform.position, new Quaternion());
            temp.GetComponent<Explosion>().SetStats(m_damagePos,(int) m_damageDim.y, (int) m_damageDim.x, m_dmg);
            temp.transform.localScale = m_explosionscale;
            Destroy(this.gameObject);
        }
    }

    public void flipdirection()
    {
        m_velocity.x *= -1;
    }

    public void SetDamagePos(Vector2 i_pos)
    {
        m_damagePos = i_pos;
    }
}
