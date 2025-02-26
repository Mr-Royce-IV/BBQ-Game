using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class dayCycle : MonoBehaviour
{
    public GameObject mainLight;

    public float timePassing = 0.1f;

    public float time;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        time += timePassing * Time.deltaTime;
        mainLight.transform.rotation = Quaternion.Euler(time, 0, 0);
    }
}
