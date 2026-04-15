using Sandbox;

public sealed class OnSceneLoadManager : GameObjectSystem, ISceneStartup
{
	public static ScoreManager scoreManager;
	public OnSceneLoadManager(Scene scene) : base(scene)
	{
		scoreManager = new ScoreManager( 0 );
	}
	
}
