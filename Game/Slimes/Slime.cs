using Godot;

public enum State
{
    Moving,
    Waiting,
    Spawning,
}

public partial class Slime : CharacterBody2D
{
    [ExportGroup("Gameplay stuff")]
    [Export] private float _randomTimerMin = 2.5f;
    [Export] private float _randomTimerMax = 4.5f;
    [Export] private float _moveDirectionRandomNumberX = 86;
    [Export] private float _moveDirectionRandomNumberY = 86;

    [ExportGroup("References to other Nodes")]
    [Export] private AnimatedSprite2D _sprite;

    private State _state = State.Spawning;
    private Vector2 _moveDirection = new(0, 0);

    private float _timeTillNextDecision = 3f;

    public override void _PhysicsProcess(double delta)
    {
        _timeTillNextDecision -= (float)delta;

        if (_state == State.Moving)
        {
            _sprite.Play("Walk");
            MoveAndSlide();
        }
        else if (_state == State.Waiting)
        {
            _sprite.Play("Idle");
        }

        if (_timeTillNextDecision <= 0)
        {
            switch (_state)
            {
                case State.Waiting:
                    _state = State.Moving;
                    DecideAndMove();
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
    }

    public void OnSpawn(Vector2 spawnPos)
    {
        Position = spawnPos;
        _sprite.Play("Spawn");
        _state = State.Spawning;
        _timeTillNextDecision = .75f;
    }

    private void DecideAndMove()
    {
        _moveDirection = new Vector2(
                        StaticHelperClass.GetFloatBetween(-_moveDirectionRandomNumberX, _moveDirectionRandomNumberX),
                        StaticHelperClass.GetFloatBetween(-_moveDirectionRandomNumberY, _moveDirectionRandomNumberY));

        Velocity = _moveDirection;
        _sprite.FlipH = Velocity.X < 0;
    }

    private void AfterStart()
    {
        _sprite.Play("Idle");

        var chance = StaticHelperClass.GetFloatBetween(0, 10);
        if (chance > 5)
        {
            _state = State.Waiting;
        }
        else
        {
            _state = State.Moving;
            DecideAndMove();
        }
    }

    private float GetRandomTime()
    {
        return StaticHelperClass.GetFloatBetween(_randomTimerMin, _randomTimerMax);
    }
}
