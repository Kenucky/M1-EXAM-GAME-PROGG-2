using UnityEngine;

public class CoinSpinner : MonoBehaviour
{
    public Vector3 spinSpeed = new Vector3(120f, 0f, 0f);

    void Update()
    {
        transform.Rotate(spinSpeed * Time.deltaTime, Space.Self);    
    }
}
