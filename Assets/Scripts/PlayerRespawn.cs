using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Vector3 spawnPoint;

    public void SetSpawn(Vector3 pos)
    {
        spawnPoint = pos;
    }

    public void Respawn()
    {
        CharacterController cc = GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        transform.position = spawnPoint;
        if (cc != null) cc.enabled = true;
    }
}
