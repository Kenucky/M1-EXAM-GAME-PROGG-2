using UnityEngine;

public class DeathZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //lose life
            if (GameManager.Instance != null)
            {
                GameManager.Instance.LoseLife();
            }

            //respawn player
            Respawn rs = other.GetComponent<Respawn>();
            if (rs != null)
            {
                rs.ReSpawn();
            }
        }
    }
}
