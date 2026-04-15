using System;
using System.Numerics;
using System.Threading.Tasks;
using Sandbox;

public sealed class Spawner : Component
{
	[Property]
	public List<WaveData> waves { get; set; }

	bool spawnerDone;
	int enemyCounter = 0;
	List<MovingEnemy> enemies;
	protected override async Task OnLoad
	()
	{
		Run();
	}

	private async Task Run()
	{
		spawnerDone = false;
		enemies = new List<MovingEnemy>();
		if ( waves == null )
		{
			throw new ArgumentNullException("Waves cannot be null");
		}
		for (int i = 0; i < waves.Count; i++)
		{
			WaveData waveData = waves[i];
			await Task.Delay( waveData.InitialDelay );
			for (int j = 0; j < waveData.EnemyCount; j++)
			{
				enemyCounter++;
				MovingEnemy enemy =  waveData.EnemyPrefab.Clone( waveData.Path[0], Rotation.Identity ).GetComponentInChildren<MovingEnemy>(  );
				enemy.OnDeath += OnEnemyDeath;
				enemy.wave = i;
				enemies.Add(enemy);
				await Task.Delay( waveData.Delay );
			}
		}
		spawnerDone = true;
	}

	private void FixedUpdate()
	{
		if ( enemies == null )
		{
			return;
		}
		for (int i = enemies.Count - 1; i >= 0; i--)
		{
			MovingEnemy enemy = enemies[i];
			enemy.Move(waves[enemy.wave].Path);
		}
	}

	void OnEnemyDeath(Enemy enemy, bool awardScore)
	{
		if(awardScore)
			OnSceneLoadManager.scoreManager.AddScore(enemy.Score);

		enemies.Remove(enemy as MovingEnemy);
		enemyCounter--;

		if (spawnerDone && enemyCounter == 0)
		{
			OnSceneLoadManager.scoreManager.EndGame(true);
		}
	}	
}
