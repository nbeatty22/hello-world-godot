using Godot;

public partial class Player : CharacterBody2D
{
	private const float Speed = 200f;
	public const int MaxHealth = 10;

	public int Ammo { get; private set; }
	public int Health { get; private set; } = MaxHealth;
	private Vector2 _lastDirection = Vector2.Right;
	private PackedScene _coinScene;
	private bool _invincible;

	[Signal]
	public delegate void AmmoChangedEventHandler(int newAmmo);

	[Signal]
	public delegate void HealthChangedEventHandler(int newHealth);

	[Signal]
	public delegate void DiedEventHandler();

	[Signal]
	public delegate void CoinShotEventHandler();

	public override void _Ready()
	{
		_coinScene = GD.Load<PackedScene>("res://scenes/Coin.tscn");

		var hurtBox = GetNode<Area2D>("HurtBox");
		hurtBox.BodyEntered += OnHurtBoxBodyEntered;

		var invTimer = GetNode<Timer>("InvincibilityTimer");
		invTimer.Timeout += () => _invincible = false;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (Health <= 0)
			return;

		Vector2 direction = Input.GetVector("ui_left", "ui_right", "ui_up", "ui_down");
		if (direction != Vector2.Zero)
			_lastDirection = direction.Normalized();
		Velocity = direction * Speed;
		MoveAndSlide();

		if (Input.IsActionJustPressed("ui_accept") && Ammo > 0)
			ShootCoin();
	}

	public void CollectCoin()
	{
		Ammo++;
		EmitSignal(SignalName.AmmoChanged, Ammo);
	}

	private void ShootCoin()
	{
		Ammo--;
		EmitSignal(SignalName.AmmoChanged, Ammo);
		EmitSignal(SignalName.CoinShot);

		var coin = _coinScene.Instantiate<Coin>();
		coin.Position = GlobalPosition + _lastDirection * 80f;
		GetParent().AddChild(coin);
		coin.Launch(_lastDirection);
	}

	private void OnHurtBoxBodyEntered(Node2D body)
	{
		if (_invincible || Health <= 0)
			return;

		if (body is Enemy)
		{
			Health--;
			EmitSignal(SignalName.HealthChanged, Health);
			_invincible = true;
			GetNode<Timer>("InvincibilityTimer").Start();

			if (Health <= 0)
				EmitSignal(SignalName.Died);
		}
	}
}
