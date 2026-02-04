using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSphereScript : MonoBehaviour
{
    private Rigidbody sphereRigidBody;
    public float speed = 10f; 

    void Start()
    {
        // Obtenemos el Rigidbody
        this.sphereRigidBody = GetComponent<Rigidbody>();
    }

    // Para físicas, es mejor usar FixedUpdate que Update
    void FixedUpdate() 
    {
        float moveH = 0;
        float moveV = 0;

        // Detectamos las teclas
        if (Input.GetKey(KeyCode.W)) moveV = 1;
        if (Input.GetKey(KeyCode.S)) moveV = -1;
        if (Input.GetKey(KeyCode.D)) moveH = 1;
        if (Input.GetKey(KeyCode.A)) moveH = -1;

        // Creamos el vector de dirección
        Vector3 movement = new Vector3(moveH, 0.0f, moveV);

        // Usamos AddForce para que la bola ruede físicamente
        sphereRigidBody.AddForce(movement * speed);
    }
}
