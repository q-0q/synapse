using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ResizeWindow : MonoBehaviour
{

    float targetRatio = 9f / 5f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Screen.SetResolution((int)(Screen.height * targetRatio), Screen.height, FullScreenMode.Windowed);
            
            
    }
}
