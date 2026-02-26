using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowPlayerX : MonoBehaviour
{
    public GameObject plane;
    private Vector3 offset;

    void Start()
    {
        // deslocamento fixo ao lado do avião
        offset = new Vector3(30, 0, 10);
    }

    void Update()
    {
        // câmera segue o avião
        transform.position = plane.transform.position + offset;
    }
}