using UnityEngine;

public class GroundCheck : MonoBehaviour
{
    public bool isGrounded;

    private void OnTriggerStay(Collider other)
    {
        if (!other.CompareTag("Player")) isGrounded = true;
    }
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) isGrounded = false;
    }
}
