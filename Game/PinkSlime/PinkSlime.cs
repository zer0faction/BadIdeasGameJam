using Godot;

public enum State
{
	Moving,
	Waiting,
    Spawning,
}

public partial class PinkSlime : CharacterBody2D
{
	[ExportGroup("References to other Nodes")]
	[Export] private AnimatedSprite2D _sprite;

	private float _speed = 32f;

	private State _state = State.Spawning;

	private float _timeTillNextDecision = 3f;

	private Vector2 MoveDirection = new Vector2(0, 0);

	private float _moveDirectionRandomNumber = 86;

	private float _randomTimerMin = 2.5f;
    private float _randomTimerMax = 4.5f;

	public override void _PhysicsProcess(double delta)
	{
		if (_timeTillNextDecision <= 0)
		{
			switch (_state)
			{
				case State.Waiting:
					_state = State.Moving;
					MoveDirection = new Vector2(
						StaticHelperClass.GetFloatBetween(-_moveDirectionRandomNumber, _moveDirectionRandomNumber),
						StaticHelperClass.GetFloatBetween(-_moveDirectionRandomNumber, _moveDirectionRandomNumber));

					Velocity = MoveDirection;

					break;
				case State.Moving:
					_state = State.Waiting;
					break;

				case State.Spawning:
					AfterStart();
                    break;
            }
			_timeTillNextDecision = GetRandomTime();

        }

		_timeTillNextDecision -= (float)delta;

		if (_state == State.Moving)
		{
			if (Velocity.X < 0)
				_sprite.FlipH = true;

			MoveAndSlide();
		}
	}

	public void SpawnSlime(Vector2 spawnPos)
	{
		Position = spawnPos;
        _sprite.Play("Spawn");
		_timeTillNextDecision = .40f;
    }

	private void AfterStart()
	{
        _sprite.Play("Idle");

        var chance = StaticHelperClass.GetFloatBetween(0, 10);
        if (chance > 5)
            _state = State.Waiting;
        else
            _state = State.Moving;

        _timeTillNextDecision = GetRandomTime();
    }

	private float GetRandomTime()
	{
        return StaticHelperClass.GetFloatBetween(_randomTimerMin, _randomTimerMax);
    }
}
