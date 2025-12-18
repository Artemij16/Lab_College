using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Scene_control : MonoBehaviour
{
    public Light sun;
    public Light[] streetLamps;
    public bool autoMode = true;
    public Material skyBoxDay;
    public Material skyBoxNight;
    public float rotationSpeed = 10f;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M))
        {
            autoMode = !autoMode;
            Debug.Log("Автоматичний режим освітлення: " + (autoMode ? "увімкнено" : "вимкнено"));
        }
        sun.transform.Rotate(Vector3.right * rotationSpeed * Time.deltaTime);
        float angleX = sun.transform.rotation.eulerAngles.x;
        if (angleX >= 20f && angleX <= 110f)
        {
            RenderSettings.skybox = skyBoxDay;
        }
        else
        {
            RenderSettings.skybox = skyBoxNight;
        }
        if (autoMode)
        {
            if (angleX > 180f || angleX < 20f)
            {
                SetLamps(true);
            }
            else
            {
                SetLamps(false);
            }
        }
    }
    void SetLamps(bool state)
    {
        foreach (Light lamp in streetLamps)
        {
            if (lamp != null)
                lamp.enabled = state;
        }
    }
}
