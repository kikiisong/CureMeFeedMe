using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LeveConfigEditor : MonoBehaviour
{
    [UnityEditor.MenuItem("Assets/创建关卡资源")]
    static public void CreateLevelConfigAsset()
    {
        LevelConfig config = ScriptableObject.CreateInstance<LevelConfig>();
        SaveAsUnityAsset(config, "Assets/Resources");
    }

    static public void SaveAsUnityAsset(LevelConfig config, string assetPath)
    {
        string assetName = string.Format("{0}/LevelConfig.asset", assetPath);

        UnityEditor.AssetDatabase.CreateAsset(config, assetName);
    }
}
