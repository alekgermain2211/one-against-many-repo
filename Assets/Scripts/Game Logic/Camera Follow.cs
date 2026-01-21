using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private Vector3 offset;
    [SerializeField] private float posXLeft, posXRight, posYUp, posYDown;
    [SerializeField] private float delay;
    [SerializeField] private float colorTimer;
    private Color cameraBackground;   


    void Start()
    {
        cameraBackground = GetComponent<Camera>().backgroundColor;
    }

    void Update()
    {
        if (player != null)
        {
            Vector3 newPos = player.position;

            newPos.x = Mathf.Clamp(newPos.x, posXLeft, posXRight);
            newPos.y = Mathf.Clamp(newPos.y, posYDown, posYUp);

            transform.position = new Vector3(newPos.x, newPos.y, transform.position.z);
        }

        if (colorTimer < delay)
        {   
            CameraBackgroundColorLerp();
        }
        else
        {
            colorTimer = 0;
        }
    }

    void CameraBackgroundColorLerp()
    {
        colorTimer += Time.deltaTime;
        float hue = Mathf.Repeat(Time.time * 0.5f, 1f);
        Color rainbowColor = Color.HSVToRGB(hue, 1f, 1f);
        cameraBackground = rainbowColor;
        GetComponent<Camera>().backgroundColor = cameraBackground;
    }
}
