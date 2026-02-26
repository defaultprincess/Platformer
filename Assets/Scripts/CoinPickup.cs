using UnityEngine;

public class CoinPickup : MonoBehaviour
{
    void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        HUDManager.Instance?.AddCoin();
        Destroy(gameObject);
    }
}
