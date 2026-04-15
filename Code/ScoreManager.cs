using System.Collections;
using System.Threading.Tasks;
using Sandbox;
using Sandbox.ActionGraphs;

public sealed class ScoreManager : Component
{
	//[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
	float score;

	public ScoreManager( float _score )
	{
		score = _score;
	}

	public void AddScore(float _score)
	{
		score += _score;
	}

	public void EndGame(bool victory)
	{
		StartEndGame(victory);
	}

	void StartEndGame(bool victory)
	{
		LoadEnd(victory);
	}

	async Task LoadEnd(bool victory) 
	{
		var endScreenPrefab = GameObject.Clone("prefabs/endscreen.prefab");

		var obj = Scene.GetAllObjects(true).FirstOrDefault(x => x.Tags.Has("endscreen"));	
	}
}
