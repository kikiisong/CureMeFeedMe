using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public Animator PlayerAnimator;
    public Transform Weapon;
    public Animator WeaponAnimator;

    private float speed = 8;

    //for hitting
    public float hitspeed = 3.0f;

    
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 ms = Input.mousePosition;
        ms = Camera.main.ScreenToWorldPoint(ms);//获取鼠标相对位置
                                                //对象的位置
        Vector3 pos = this.transform.position;
        float angle; //计算鼠标位置与对象位置之间的角度
        Vector2 targetDir = ms - pos;
        angle = Vector2.Angle(targetDir, Vector3.up);
        if (ms.x > pos.x)
        {
            angle = -angle;
        }
        Weapon.transform.eulerAngles = new Vector3(0, 0, angle);

        if (Input.GetMouseButtonDown(0))
        {
            WeaponAnimator.Play("hit");
        }


        var h = Input.GetAxis("Horizontal");
        var v = Input.GetAxis("Vertical");
        this.transform.Translate(new Vector3(h, v, 0) * speed * Time.deltaTime);

        if(h == 0 && v == 0)
        {
            PlayerAnimator.Play("idle");
        }
        else
        {
            PlayerAnimator.Play("run");
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.collider.gameObject.GetComponent<FoodObject>() != null)
        {
            Debug.Log("player collided with food");
            //can hit it
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.gameObject.GetComponent<FoodObject>() != null)
        {
            Debug.Log("player no longer colliding with food");
            //can't hit it anymore
        }


        var a = GetComponent<CapsuleCollider2D>();
    }

    public void TriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<FoodObject>() != null)
        {
            Debug.Log("player no longer colliding with food");
            //can't hit it anymore
        }

    }

    //trigger on mouse down & if colliding with food
    public void HitFood()
    {

    }
}
