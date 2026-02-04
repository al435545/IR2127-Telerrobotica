using UnityEngine;

public class CameraStayFixed : MonoBehaviour
{
    private Vector3 initialWorldOffset;
    private Quaternion initialRotation;

    void Start()
    {

        initialWorldOffset = transform.position - transform.parent.position;
        initialRotation = transform.rotation;
    }

    void LateUpdate()
    {

        transform.position = transform.parent.position + initialWorldOffset;

        transform.rotation = initialRotation;
    }
}
