using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyTypeData", menuName = "Scriptable Objects/EnemyType")]
public class EnemyTypeData : ScriptableObject
{
    [Tooltip("The name of this enemy. For display purposes.")]
    public string enemyName;
    [Tooltip("A key to represent this enemy. Must be unqiue. Duplicate enemies will be skipped.")]
    public string key;
    [Tooltip("An icon that will be shown to represent this enemy.")]
    public Texture2D enemyIcon;
    [Tooltip("A color to set the enemy to.")]
    public Color enemyColor = Color.white;
    [Tooltip("A list of stats and weights that determine what this enemy values. Unset stats will use perlin noise to determine weight.")]
    public List<EnemyTypeStatWeight> valuedStats;
    [Tooltip("A factor that determines how much weight is given to perlin noise based stats.")]
    [Range(0.0f,1.0f)]
    public float perlinNoiseFactor = 1.0f;
}

[System.Serializable]
public class EnemyTypeStatWeight
{
    public EnemyStatData enemyStatData;
    [Range(0.0f,1.0f)]
    public float enemyWeight;
}
