using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class King : MonoBehaviour
{
    public bool need_teeth;
    public int missing_teeth;
    public Animator KingAnimator;
    // Start is called before the first frame update
    void Start()
    {
        need_teeth = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    //private void OnCollisionEnter2D(Collision2D collision)
    //{
    //    var foodObj = collision.collider.gameObject.GetComponent<FoodObject>();
    //    if (foodObj != null)
    //    {
    //        Debug.Log("king collided with food");
    //        //food disappears
    //        Destroy(collision.collider.gameObject);
    //        //score or king reacts

            
    //        GameController.Instance.EatFood(foodObj.foodType);
    //    }
    //}

    private void OnTriggerEnter2D(Collider2D collision)
    {
        var foodObj = collision.GetComponent<FoodObject>();
        if (foodObj != null)
        {
            Debug.Log("king collided with food");
            //food disappears
            Destroy(collision.gameObject);
            //score or king reacts


            GameController.Instance.EatFood(foodObj.foodType);
        }
    }
}
