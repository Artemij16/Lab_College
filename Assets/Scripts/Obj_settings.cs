using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Obj_settings : MonoBehaviour
{
    public Material matDefault;
    public Material matAlt;

    private GameObject[] walls;
    private GameObject[] environment;

    void Start()
    {
        walls = GameObject.FindGameObjectsWithTag("Wall");
        environment = GameObject.FindGameObjectsWithTag("Environment");
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ChangeWallsMaterial(matDefault);
            Debug.Log("Матеріал стін: стандартний");
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            ChangeWallsMaterial(matAlt);
            Debug.Log("Матеріал стін: альтернативний");
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetEnvironmentPassable(true);
            Debug.Log("Об’єкти стали прохідними");
        }
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SetEnvironmentPassable(false);
            Debug.Log("Об’єкти непрохідні");
        }
    }

    void ChangeWallsMaterial(Material mat)
    {
        foreach (GameObject wall in walls)
        {
            Renderer rend = wall.GetComponent<Renderer>();
            if (rend != null)
                rend.material = mat;
        }
    }
    void SetEnvironmentPassable(bool passable)
    {
        foreach (GameObject obj in environment)
        {
            Collider col = obj.GetComponent<Collider>();
            Rigidbody rb = obj.GetComponent<Rigidbody>();

            if (col != null)
                col.enabled = !passable;

            if (rb != null)
                rb.isKinematic = passable;
        }
    }
}
