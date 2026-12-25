using UnityEngine;

public class ParallaxLayer : MonoBehaviour
{
    [SerializeField] private Transform cam;
    [SerializeField] private float parallaxX = 0.25f;
    private float startCamX;
    private float startLayerX;

    void Start()
    {
        if (cam == null && Camera.main != null)
        {
            cam = Camera.main.transform;
        }
        startCamX = cam.position.x;
        startLayerX = transform.position.x;
    }

    void LateUpdate()
    {
        float camDeltaX = cam.position.x - startCamX;
        Vector3 posn = transform.position;
        posn.x = startLayerX + (camDeltaX * parallaxX);
        transform.position = posn;
    }
}
