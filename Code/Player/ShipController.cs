using Sandbox;

public sealed class ShipController : Component
{
	
	[Property] private ObjectPool projectilePool { get; set; }
	// [Property] InputActionAsset actionAsset;
	
	[Property] float speed { get; set; }
	[Property, RequireComponent] private Rigidbody rb { get; set; }

	// InputAction move;
	// InputAction fire;
	// InputAction special;

	Vector2 moveBy;

	protected override void OnAwake()
	{
		base.OnAwake();
		// rb = GetComponent<Rigidbody>();
	}

	protected override void OnUpdate()
	{
		moveBy = Input.AnalogMove;
		if ( Input.Pressed( "Fire" ) )
		{
			GameObject proj = projectilePool.GetObject( GameObject.WorldPosition );
			proj.GetComponent<Projectile>().Init();
		}
	}

	protected override void OnFixedUpdate()
	{
		base.OnFixedUpdate();
		rb.GameObject.WorldPosition += new Vector3(0, moveBy.y, moveBy.x) * speed;
		
	}
}
