using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy2 : MonoBehaviour
{   private float timeAlive;
    private float waveWidth = 1.5f;     //how wide the swing is
    private float waveFrequency = 2f;   //how fast it swings

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeAlive += Time.deltaTime;
        transform.Translate(new Vector3(Mathf.Cos(timeAlive * waveFrequency) * waveWidth, -1, 0) * Time.deltaTime * 3f);
        if (transform.position.y < -6.5f)
        {
            Destroy(this.gameObject);
        }
    }
}
