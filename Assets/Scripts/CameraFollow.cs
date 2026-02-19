using UnityEngine;
using UnityEngine.InputSystem;

public class CameraFollow : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Follow Settings")]
    public bool followTarget = true;
    public float followSmoothTime = 0.15f;
    public Vector2 deadZone = new Vector2(2f, 0f);

    [Header("Manual Scroll (cursor keys)")]
    public bool allowManualScroll = true;
    public float scrollSpeed = 10f;

    [Header("Bounds")]
    public float minX = 0f;
    public float maxX = 200f;

    Vector3 _velocity;
    float _targetX;

    void Start()
    {
        _targetX = transform.position.x;
    }

    void LateUpdate()
    {
        if (allowManualScroll)
        {
            float input = 0f;
            if (Keyboard.current.rightArrowKey.isPressed) input += 1f;
            if (Keyboard.current.leftArrowKey.isPressed) input -= 1f;
            _targetX += input * scrollSpeed * Time.deltaTime;
        }

        if (followTarget && target != null)
        {
            float diff = target.position.x - transform.position.x;
            if (Mathf.Abs(diff) > deadZone.x)
                _targetX = target.position.x - Mathf.Sign(diff) * deadZone.x;
        }

        _targetX = Mathf.Clamp(_targetX, minX, maxX);

        Vector3 desiredPos = new Vector3(_targetX, transform.position.y, transform.position.z);
        transform.position = Vector3.SmoothDamp(transform.position, desiredPos, ref _velocity, followSmoothTime);
    }
}