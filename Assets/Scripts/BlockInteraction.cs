using UnityEngine;
using UnityEngine.InputSystem;

public class BlockInteraction : MonoBehaviour
{
    [Header("Settings")]
    public float raycastDistance = 100f;
    public LayerMask blockLayerMask = ~0;

    [Header("Brick Break Effect")]
    public GameObject brickBreakEffectPrefab;

    [Header("Coin Popup")]
    public GameObject coinPopupPrefab;
    public float coinPopupHeight = 1.5f;
    public float coinPopupDuration = 0.5f;

    Camera _cam;

    void Start()
    {
        _cam = Camera.main;
    }

    void Update()
    {
        if (Mouse.current == null || !Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = _cam.ScreenPointToRay(mousePos);
        Debug.DrawRay(ray.origin, ray.direction * raycastDistance, Color.red, 2f);

        if (!Physics.Raycast(ray, out RaycastHit hit, raycastDistance, blockLayerMask))
        {
            Debug.Log("Raycast hit nothing");
            return;
        }

        Debug.Log($"Hit: {hit.collider.gameObject.name}");

        GameObject hitObject = hit.collider.gameObject;

        QuestionBlock qb = hitObject.GetComponent<QuestionBlock>();
        BrickBlock bb = hitObject.GetComponent<BrickBlock>();

        Debug.Log($"BrickBlock: {bb != null}, QuestionBlock: {qb != null}");

        if (bb != null)
            HandleBrickHit(hitObject);
        else if (qb != null)
            HandleQuestionHit(hitObject, qb);
    }

    void HandleBrickHit(GameObject brick)
    {
        if (brickBreakEffectPrefab != null)
            Instantiate(brickBreakEffectPrefab, brick.transform.position, Quaternion.identity);

        HUDManager.Instance?.AddScore(50);
        Destroy(brick);
    }

    void HandleQuestionHit(GameObject questionBlock, QuestionBlock qb)
    {
        if (qb.IsExhausted)
            return;

        if (coinPopupPrefab != null)
        {
            Vector3 popupPos = questionBlock.transform.position + Vector3.up * coinPopupHeight;
            GameObject popup = Instantiate(coinPopupPrefab, popupPos, Quaternion.identity);
            Destroy(popup, coinPopupDuration);
        }

        HUDManager.Instance?.AddCoin();
        qb.OnHit();
    }
}