using UnityEngine;

public class GoalTrigger : MonoBehaviour
{
    bool _triggered;

    void Awake()
    {
        Collider col = GetComponent<Collider>();
        if (col != null) col.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (_triggered) return;
        if (other.GetComponent<CharacterControllerDriver>() == null) return;

        _triggered = true;
        HUDManager.Instance?.ShowWin();
    }
}