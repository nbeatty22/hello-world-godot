using Godot;

public partial class Main : Node2D
{
	private Label _ammoLabel;
	private Label _killsLabel;
	private ProgressBar _healthBar;
	private Label _gameOverLabel;
	private PackedScene _coinScene;
	private PackedScene _enemyScene;
	private Timer _coinTimer;
	private Timer _enemyTimer;
	private Timer _difficultyTimer;
	private SfxPlayer _sfx;
	private int _kills;
	private int _lastAmmo;

	public override void _Ready()
	{
		_ammoLabel = GetNode<Label>("UI/AmmoLabel");
		_killsLabel = GetNode<Label>("UI/KillsLabel");
		_healthBar = GetNode<ProgressBar>("UI/HealthBar");
		_gameOverLabel = GetNode<Label>("UI/GameOverLabel");
		_coinScene = GD.Load<PackedScene>("res://scenes/Coin.tscn");
		_enemyScene = GD.Load<PackedScene>("res://scenes/Enemy.tscn");

		_sfx = GetNode<SfxPlayer>("SfxPlayer");

		var player = GetNode<Player>("Player");
		player.CoinShot += OnCoinShot;
		player.AmmoChanged += OnAmmoChanged;
		player.HealthChanged += OnHealthChanged;
		player.Died += OnPlayerDied;

		_coinTimer = GetNode<Timer>("CoinTimer");
		_coinTimer.Timeout += SpawnCoin;

		_enemyTimer = GetNode<Timer>("EnemyTimer");
		_enemyTimer.Timeout += SpawnEnemy;

		_difficultyTimer = GetNode<Timer>("DifficultyTimer");
		_difficultyTimer.Timeout += IncreaseDifficulty;

		foreach (var child in GetChildren())
		{
			if (child is Enemy enemy)
				enemy.Killed += OnEnemyKilled;
		}
	}

	private void OnAmmoChanged(int newAmmo)
	{
		_ammoLabel.Text = $"Ammo: {newAmmo}";
		if (_lastAmmo < newAmmo)
			_sfx.PlayPickup();
		_lastAmmo = newAmmo;
	}

	private void OnCoinShot()
	{
		_sfx.PlayShoot();
	}

	private void OnHealthChanged(int newHealth)
	{
		_healthBar.Value = newHealth;
	}

	private void OnPlayerDied()
	{
		_gameOverLabel.Visible = true;
		_coinTimer.Stop();
		_enemyTimer.Stop();
		_difficultyTimer.Stop();
	}

	private void OnEnemyKilled()
	{
		_kills++;
		_killsLabel.Text = $"Kills: {_kills}";
		_sfx.PlayKill();
	}

	private void IncreaseDifficulty()
	{
		if (_enemyTimer.WaitTime > 1.0)
			_enemyTimer.WaitTime -= 1.0;
	}

	private void SpawnCoin()
	{
		var viewport = GetViewportRect().Size;
		var margin = 80f;
		var x = (float)GD.RandRange(margin, viewport.X - margin);
		var y = (float)GD.RandRange(margin, viewport.Y - margin);

		var coin = _coinScene.Instantiate<Coin>();
		coin.Position = new Vector2(x, y);
		AddChild(coin);
	}

	private void SpawnEnemy()
	{
		var viewport = GetViewportRect().Size;
		var edge = GD.Randi() % 4;
		float x, y;

		switch (edge)
		{
			case 0:
				x = (float)GD.RandRange(0, viewport.X);
				y = -40f;
				break;
			case 1:
				x = (float)GD.RandRange(0, viewport.X);
				y = viewport.Y + 40f;
				break;
			case 2:
				x = -40f;
				y = (float)GD.RandRange(0, viewport.Y);
				break;
			default:
				x = viewport.X + 40f;
				y = (float)GD.RandRange(0, viewport.Y);
				break;
		}

		var enemy = _enemyScene.Instantiate<Enemy>();
		enemy.Position = new Vector2(x, y);
		enemy.Killed += OnEnemyKilled;
		AddChild(enemy);
	}
}
