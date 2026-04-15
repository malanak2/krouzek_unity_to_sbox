using Sandbox;

public sealed class Player : Component, Component.ICollisionListener, IDamagable
{
	[Property] private float maxHealth { get; set; }

	public float MaxHealth => maxHealth;
	
	[Property] float health;

	public float Health { get; set; }

	public void OnDeath()
	{
		Log.Info("Game lost"  );
		OnSceneLoadManager.scoreManager.EndGame( false );
	}

	public void OnCollisionStart( Collision collision )
	{
		if ( collision.Other.GameObject.Tags.Has( "enemy" ) )
		{
			((IDamagable)this).ReceiveDamage(20);
			collision.Other.GameObject.GetComponent<IDamagable>().ReceiveDamage(20);
		}
	}
}
