using Sandbox;

[AssetType(Name= "Wave Data",Extension = "wave", Category = "wave")]
public class WaveData : GameResource
{
	[Property] public GameObject EnemyPrefab { get; set; }
    
	[Property] public int EnemyCount { get; set; }
    
	[Property] public int Delay { get; set; }
    
	[Property] public int InitialDelay { get; set; }
    
	[Property] public List<Vector2> Path { get; set; }
}
