using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveSphereScript : MonoBehaviour
{
    private Rigidbody sphereRigidBody;
    // Añade esta línea. Un valor de 10 suele ser bueno para empezar.
    public float speed = 10f; 

    void Start()
    {
        this.sphereRigidBody = GetComponent<Rigidbody>();
    }

    void Update()
    {
        // Multiplicamos por 'speed' para que deje de ser lento
        if (Input.GetKey(KeyCode.W)) {
            this.sphereRigidBody.MovePosition(transform.position + transform.forward * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.S)) {
            this.sphereRigidBody.MovePosition(transform.position - transform.forward * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.D)) {
            this.sphereRigidBody.MovePosition(transform.position + transform.right * speed * Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A)) {
            this.sphereRigidBody.MovePosition(transform.position - transform.right * speed * Time.deltaTime);
        }
    }
}
