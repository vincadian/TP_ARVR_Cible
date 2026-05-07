using UnityEngine;

public class FollowTarget : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 0.2f, 0);

    Camera cam;

    void Start()
    {
        cam = Camera.main;
    }

    void Update()
    {
        if (target == null) return;

        transform.position = target.position + offset;
        transform.LookAt(cam.transform);
        transform.Rotate(0, 180f, 0);
    }
}