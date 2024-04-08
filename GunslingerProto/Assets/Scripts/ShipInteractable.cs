using UnityEngine;

public class ShipInteractable : MonoBehaviour
{
    private bool m_ShouldCheckForInput = false;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("[ShipInteractable] ship entered");
        m_ShouldCheckForInput = true;
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("[ShipInteractable] ship exited");
        m_ShouldCheckForInput = false;
    }

    protected virtual void OnSpacePressed() {}

    protected virtual void OnBackspacePressed() {}

    private void Update()
    {
        if (m_ShouldCheckForInput)
        {
            //Check input
            if (Input.GetKeyDown(KeyCode.Space))
            {
                OnSpacePressed();
            }
            //Check input
            if (Input.GetKeyDown(KeyCode.Backspace))
            {
                OnBackspacePressed();
            }
        }
    }
}
