using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameController : MonoBehaviour
{
    //a class for keeping scores, trigger game over, initiate objects, etc.
    public static GameController Instance;

    public Rect SpawnArea;
    public List<Transform> WanderPoints;
    public Player PlayerController;
    public Image Img;
    public Text Number;
    public List<LevelConfig> LevelConfigList;
    public List<FoodAsset> FoodAssetList;

    private LevelConfig currentLevelConfig;
    private FoodType targetFoodType;
    public FoodType TargetFoodType
    {
        get { return targetFoodType; }
    }
    private int currentLevel = 0;
    private List<float> timeCountList = new List<float>();
    private Dictionary<FoodType, int> foodMap = new Dictionary<FoodType, int>();

    void Awake()
    {
        Instance = this;
    }

    // Start is called before the first frame update
    void Start()
    {
        foodMap.Clear();
        timeCountList.Clear();

        currentLevelConfig = LevelConfigList[currentLevel];
        targetFoodType = currentLevelConfig.TargetFoodType;
        Debug.Log(targetFoodType.ToString());
        var asset = FoodAssetList.Find(x => x.Type == targetFoodType);
        Img.sprite = asset.Sp;
        Number.text = $"x{currentLevelConfig.TargetFoodNumber}";
        foreach(var ele in currentLevelConfig.FoodList)
        {
            timeCountList.Add(Random.Range(ele.RefreshIntervalLower, ele.RefreshIntervalUpper));
            foodMap[ele.Type] = 0;
        }

    }

    // Update is called once per frame
    void Update()
    {
        for(int i = 0; i < currentLevelConfig.FoodList.Count; i++)
        {
            var levelFoodConfig = currentLevelConfig.FoodList[i];
            timeCountList[i] = timeCountList[i] - Time.deltaTime;
            if(timeCountList[i] < 0)
            {
                timeCountList[i] = Random.Range(levelFoodConfig.RefreshIntervalLower, levelFoodConfig.RefreshIntervalUpper);
                if (foodMap[levelFoodConfig.Type] < levelFoodConfig.MaxNumber) {
                    int num = levelFoodConfig.MaxNumber - foodMap[levelFoodConfig.Type];
                    num = Mathf.Min(Random.Range(levelFoodConfig.RefreshNumLower, levelFoodConfig.RefreshNumUpper), num);
                    for (int ii = 0; ii < num; ii++)
                    {
                        var asset = FoodAssetList.Find(x => x.Type == levelFoodConfig.Type);
                        var go = Instantiate(asset.Prefab);
                        go.transform.position = new Vector3(SpawnArea.x + Random.Range(0, SpawnArea.width), SpawnArea.y + Random.Range(0, SpawnArea.height), 0);
                        foodMap[levelFoodConfig.Type]++;
                    }
                }
            }
        }
    }

    public void DestroyFood(FoodType type)
    {
        if(foodMap.ContainsKey(type)){
            foodMap[type]--;
        }
    }

    public Vector3 GetRandomWanderPoint()
    {
        int index = Random.Range(0, WanderPoints.Count);
        return WanderPoints[index].position;
    }
}
