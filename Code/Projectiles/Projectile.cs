using Sandbox;
using System;
public sealed class Projectile : Component, Component.ICollisionListener
{
	[Property] private float speed { get; set; } = 1;
	[Property] private int damage { get; set; }= 1;
	[Property, RequireComponent] private Rigidbody rigidbody2 { get; set; }

	public Action<GameObject> returnToPool;

	public void Init()
	{
		rigidbody2.Gravity = false;
		rigidbody2.ApplyImpulse( new Vector3( 0,0,1 ) * speed);
	}

	public void OnCollisionStart( Collision collision )
	{
		if ( collision.Other.GameObject.Tags.Has( "enemy" ) )
		{
			collision.Other.GameObject.GetComponent<IDamagable>().ReceiveDamage( damage );
			returnToPool( GameObject );
		} else if ( collision.Other.GameObject.Tags.Has( "wall" ) )
		{
			returnToPool( GameObject );
		}
	}
}
