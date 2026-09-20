using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private Vector2Int m_coord;
    [SerializeField] private bool m_walkable = true;
    [SerializeField] private bool m_blocksLoS;
    [SerializeField] private GameObject m_occupyingObject;

    public Vector2Int Coord => m_coord;
    public bool Walkable => m_walkable;
    public bool BlocksLoS => m_blocksLoS;
    public GameObject OccupyingObject => m_occupyingObject;
    public bool IsVacant => m_occupyingObject == null;

    public void Configure(Vector2Int coord, bool walkable, bool blocksLoS)
    {
        m_coord = coord;
        m_walkable = walkable;
        m_blocksLoS = blocksLoS;
        name = $"({coord.x},{coord.y})";
    }

    public void SetOccupyingObject(GameObject occupant)
    {
        m_occupyingObject = occupant;
    }

    public GameObject GetOccupyingObject()
    {
        return m_occupyingObject;
    }
}
