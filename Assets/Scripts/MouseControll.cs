using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MouseControll : MonoBehaviour
{
    public Renderer rend;
    private Joint joint;
    private bool isHovered = false;

    void Start()
    {
        rend = GetComponent<Renderer>();
        joint = GetComponent<Joint>();
    }

    void OnMouseEnter()
    {
        isHovered = true;
        rend.material.color = Color.red;
    }

    void OnMouseOver()
    {
        rend.material.color -= new Color(0.1f, 0f, 0f) * Time.deltaTime;
        if (Input.GetKeyDown(KeyCode.O))
        {
            if (joint != null)
            {
                Destroy(joint);
            }
        }
    }

    void OnMouseExit()
    {
        isHovered = false;
        rend.material.color = Color.white;
    }
}
