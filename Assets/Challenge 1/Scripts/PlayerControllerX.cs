using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public float speed;
    public float rotationSpeed;
    public float verticalInput;

    void FixedUpdate()
    {
        // input do utilizador (setas ↑ ↓ ou W/S)
        verticalInput = Input.GetAxis("Vertical");

        // avião avança de forma controlada
        transform.Translate(Vector3.forward * speed * Time.deltaTime);

        // avião inclina SOMENTE com input (inverter sinal para subir ao pressionar W/↑)
        transform.Rotate(Vector3.right * rotationSpeed * -verticalInput * Time.deltaTime);
    }
}