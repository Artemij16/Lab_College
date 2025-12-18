using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    private float mouseMoveY = 0f;

    void Update()
    {
        HeadRotate();
    }

    void HeadRotate()
    {
        mouseMoveY -= Input.GetAxis("Mouse Y") * 1f;
        mouseMoveY = Mathf.Clamp(mouseMoveY, -45f, 45f);
        transform.localRotation = Quaternion.Euler(mouseMoveY, 0f, 0f);
    }
}
