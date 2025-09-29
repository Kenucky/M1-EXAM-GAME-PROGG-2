using UnityEngine;

public class BouncyBall : MonoBehaviour
{
    public float bounceForce = 15f;
    public Vector3 bounceDirection = Vector3.up;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMovement pm = other.GetComponent<PlayerMovement>();
            if (pm != null)
            {
                pm.Bounce(bounceDirection.normalized * bounceForce);
            }
        }
    }
}
