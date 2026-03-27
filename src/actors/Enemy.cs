using Godot;

public partial class Enemy : CharacterBody2D
{
	private const float Speed = 60f;
	private Node2D _target;

	[Signal]
	public delegate void KilledEventHandler();

	public override void _Ready()
	{
		_target = GetTree().GetFirstNodeInGroup("player") as Node2D;
	}

	public override void _PhysicsProcess(double delta)
	{
		if (_target == null)
			return;

		var direction = (_target.GlobalPosition - GlobalPosition).Normalized();
		Velocity = direction * Speed;
		MoveAndSlide();
	}

	public void Hit()
	{
		EmitSignal(SignalName.Killed);
		QueueFree();
	}
}
