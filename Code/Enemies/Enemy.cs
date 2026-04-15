using System;
using Sandbox;

public class Enemy : Component, IDamagable
{
//[SerializeField] float armor;
	public event Action<Enemy, bool> OnDeath;

	public float Health { get; set; }
	public float Score { get; set; }

	void IDamagable.OnDeath()
	{
		OnDeath?.Invoke(this, true);
		Destroy();
	}

	protected void DestroySelf() 
	{
		OnDeath?.Invoke(this, false);
		Destroy();
	}	
}
