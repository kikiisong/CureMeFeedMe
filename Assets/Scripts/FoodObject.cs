using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FoodObject : MonoBehaviour
{
    // could be the parent class for different types of food if needed

    public Animator foodAnimator;

    public bool isHitted;
    public Vector2 movingDir;
    public float hitspeed = 5.0f;
    // Start is called before the first frame update
    void Start()
    {
        isHitted = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isHitted)
        {
            if(Math.Abs(transform.position.x) > 20 || Math.Abs(transform.position.y) > 10)
            {
                Destroy(gameObject);
            }else
            {
                transform.position += new Vector3(movingDir.x, movingDir.y, 0) * hitspeed * Time.deltaTime;
            }
            if(foodAnimator != null) foodAnimator.Play("chef_rotate");
        }
        else
        {
            //foodAnimator.Play("chef_walk");
        }
    }
}
