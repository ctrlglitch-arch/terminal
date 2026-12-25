using UnityEngine;

public class CameraFollow2D : MonoBehaviour
{
    [Header("Camera Follow Settings")]
    public Transform target;
    public float smoothTime = 0.18f;

    [Header("Look Ahead")]
    public float lookAheadDistance = 2.5f;
    public float lookAheadSmoothTime = 0.35f;

    [Header("Camera Bounds")]
    public bool useBounds = true;
    public float minX = -3.11f;
    public float maxX = 3.11f;

    private float velocityX;
    private float lookAheadVelocity;
    private float currentLookAhead;
    private float facingDir = 1f;
    private float lastTargetX;

    void Start()
    {
        if (target != null)
            lastTargetX = target.position.x;
    }

    void LateUpdate()
    {
        if (target == null)
            return;

        if (Time.deltaTime > 0f)
        {
            float speedX = (target.position.x - lastTargetX) / Time.deltaTime;

            if (Mathf.Abs(speedX) > 0.1f)
                facingDir = Mathf.Sign(speedX);
        }

        lastTargetX = target.position.x;

        float targetLookAhead = facingDir * lookAheadDistance;

        currentLookAhead = Mathf.SmoothDamp(
            currentLookAhead,
            targetLookAhead,
            ref lookAheadVelocity,
            lookAheadSmoothTime
        );

        float desiredX = target.position.x + currentLookAhead;

        if (useBounds)
            desiredX = Mathf.Clamp(desiredX, minX, maxX);

        float smoothX = Mathf.SmoothDamp(
            transform.position.x,
            desiredX,
            ref velocityX,
            smoothTime
        );

        transform.position = new Vector3(
            smoothX,
            transform.position.y,
            transform.position.z
        );
    }
}
