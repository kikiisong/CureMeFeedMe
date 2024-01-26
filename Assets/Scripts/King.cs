using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class King : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject.GetComponent<FoodObject>() != null)
        {
            Debug.Log("king collided with food");
            //food disappears
            Destroy(collision.collider.gameObject);
            //score or king reacts

        }
    }
}
