using Sandbox;

public class MovingEnemy : Enemy
{
	public float speed;
	public int currentWaypoint = 1;
	public int wave;
	[Property, RequireComponent] private Rigidbody rb { get; set; }

	protected override void OnAwake()
	{
		base.OnAwake();
	}

	public void Move(List<Vector2> map)
	{
		Vector2 vector2 = map[currentWaypoint];
		Vector3 target = new Vector3(vector2.x, vector2.y, 0f);
		Vector3 current = WorldPosition;
		Vector3 direction = target - current;
		float distance = direction.Length;
		float maxDistanceDelta = speed;
		if ( distance <= maxDistanceDelta || distance == 0f )
		{
			rb.WorldPosition =  target;
		}
		else
		{
			rb.WorldPosition = current + (direction / distance) * maxDistanceDelta;	
		}

		if (Vector2.Distance(rb.WorldPosition, vector2) < 0.1f)
		{
			currentWaypoint++;
			if(currentWaypoint == map.Count)
				DestroySelf();
		}
	}
}
