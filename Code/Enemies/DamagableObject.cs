using Sandbox;

public abstract class DamagableObject : Component
{
	public float Health;

	public virtual void TakeDamage(float damage)
	{
		Health -= damage;
		if (Health <= 0)
			OnDeath();
	}

	protected abstract void OnDeath();
}
