using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Tooltip("Câmera ou objeto que o fundo deve seguir")]
    public Transform follow;

    [Tooltip("Quanto menor, mais distante parece")]
    public float multiplier = 0.2f;

    private Vector3 lastPos;

    void Start() {
        if (!follow)
            follow = Camera.main.transform;

        lastPos = follow.position;
    }

    void LateUpdate() {
        Vector3 delta = follow.position - lastPos;
        transform.position += new Vector3(delta.x * multiplier, delta.y * multiplier, 0);
        lastPos = follow.position;
    }
}

