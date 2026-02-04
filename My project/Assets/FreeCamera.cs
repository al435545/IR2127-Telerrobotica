using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public GameObject Sphere; // Aquí arrastraremos la pelota
    public Vector3 offset;    // La distancia de separación

    void Start()
    {
        // Calculamos la distancia inicial para mantenerla siempre
        offset = transform.position - Sphere.transform.position;
    }

    void LateUpdate()
    {
        // Movemos la cámara a la posición de la pelota + el margen
        // Pero NO tocamos la rotación (transform.rotation)
        transform.position = Sphere.transform.position + offset;
    }
}
