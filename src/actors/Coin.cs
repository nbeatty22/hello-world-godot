using Godot;

public partial class Coin : Area2D
{
	private bool _isProjectile;
	private Vector2 _direction;
	private const float ProjectileSpeed = 400f;

	public override void _Ready()
	{
		BodyEntered += OnBodyEntered;
	}

	public override void _Process(double delta)
	{
		if (!_isProjectile)
			return;

		Position += _direction * ProjectileSpeed * (float)delta;

		if (!GetViewportRect().HasPoint(Position))
			QueueFree();
	}

	public void Launch(Vector2 direction)
	{
		_isProjectile = true;
		_direction = direction;
		GetNode<Sprite2D>("Sprite2D").Modulate = new Color(0.3f, 0.8f, 1f);
	}

	private void OnBodyEntered(Node2D body)
	{
		if (!_isProjectile && body is Player player)
		{
			player.CollectCoin();
			QueueFree();
		}
		else if (_isProjectile && body is Enemy enemy)
		{
			enemy.Hit();
			QueueFree();
		}
	}
}
