using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class GameController : MonoBehaviour
{
    //a class for keeping scores, trigger game over, initiate objects, etc.
    public static GameController Instance;

    public Rect SpawnArea;
    public float interval = 2f;
    public GameObject ChefObject;

    private float timeCount = 0;

    void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeCount += Time.deltaTime;
        if(timeCount > interval)
        {
            timeCount = 0;
            var go = Instantiate(ChefObject);
            go.transform.position = new Vector3( SpawnArea.x + Random.Range(0, SpawnArea.width), SpawnArea.y + Random.Range(0, SpawnArea.height), 0);
        }
    }
}
