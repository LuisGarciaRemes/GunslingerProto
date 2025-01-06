using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CameraController : MonoBehaviour
{
    
   [SerializeField] public Transform lookAtTransform;
   [SerializeField] public DecalProjector scannerDecal;
   private MovementMode m_CurrMode = MovementMode.Static;
   public MovementMode currMode
   {
       set
       {
           m_CurrMode = value;
           if (m_CurrMode == MovementMode.Static)
           {
               transform.position = m_OGPos;
           }
       }
       get { return m_CurrMode; }
   }
   public Vector3 followPos = Vector3.zero;
   public static CameraController I = null;
   private Vector3 m_OGPos = Vector3.zero;
   public Vector3 ogPosition => m_OGPos;
   
   public enum MovementMode
   {
       Static,Follow
   };

   private void Awake()
   {
       if (I == null)
       {
           I = this;
       }
       
       m_OGPos = Camera.main.transform.position;
   }

   // Update is called once per frame
    void Update()
    {
        if(lookAtTransform)
            transform.LookAt(lookAtTransform);

        if (currMode == MovementMode.Follow)
        {
            transform.position = followPos;
        }
    }
}
