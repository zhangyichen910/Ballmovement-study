using System;
using Unity.Mathematics;
using UnityEngine;

public class Ballmovement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    
       public float speed = 3f;
       public float rightside = 5f;
       public float leftside = -5f;
    [Range(0f, 0.95f)]
    public float slowMiddle = 0.7f;
    private  bool movingRight = true;
    public float waitTime = 5f;

    public bool isWaiting = false;
    private float progress = 0f;
    private float waitTime1 = 0f;

    // Update is called once per frame
    void Update()
    {if(isWaiting)
        {
            waitTime1 += Time.deltaTime;
            if(waitTime1>=waitTime)
            {
                isWaiting = false ;
                movingRight = !movingRight;
                progress = 0f;
                waitTime1 = 0f;
            }
            return;
        }
        float distance = Mathf.Abs(rightside - leftside);
        if (speed<=0||distance<=0)
        {
            return;
        }
        progress += speed * Time.deltaTime/distance ;
        float t = Mathf.Clamp01(progress);
        float curveValue = t+ slowMiddle*Mathf.Sin(2f * Mathf.PI * t) / (2f * Mathf.PI);
        float x;
        if(movingRight)
        {
            x = Mathf.Lerp(leftside, rightside, curveValue);
        }
        else
        {
            x = Mathf.Lerp(rightside, leftside, curveValue);

        }
        transform.position = new Vector3(x, transform.position.y, transform.position.z);
        if(progress>=1f)
        {
            progress = 1f;
            isWaiting = true;
            waitTime1 = 0f;
        }
        
        
        
        
    }
}
