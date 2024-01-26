using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum FoodType
{
    Good,
    Bad,
}

public class FoodObject : MonoBehaviour
{
    // could be the parent class for different types of food if needed

    public Animator foodAnimator;

    public bool isHitted;
    public Vector2 movingDir;
    public float hitspeed = 5.0f;
    public FoodType foodType;
    public float moveSpeed = 5.0f;
    public string hittedAnimationName;

    private Vector3 targetPos;
    
    // Start is called before the first frame update
    void Start()
    {
        isHitted = false;
        targetPos = GameObject.Find("King").transform.position;
    }

    // Update is called once per frame
    protected void Update()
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
            if(foodAnimator != null) foodAnimator.Play(hittedAnimationName);
        }
        else
        {
            //foodAnimator.Play("chef_walk");
            Vector3 dir = (targetPos - transform.position).normalized;
            if (foodType == FoodType.Bad)
            {
                transform.position += new Vector3(dir.x, dir.y, 0) * moveSpeed * Time.deltaTime;
            }
        }
    }
}
