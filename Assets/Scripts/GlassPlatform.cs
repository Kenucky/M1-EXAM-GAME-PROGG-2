using UnityEngine;

public class GlassPlatform : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
         Destroy(gameObject); //destroy glass
    }
}
