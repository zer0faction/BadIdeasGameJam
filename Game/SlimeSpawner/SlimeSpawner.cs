using Godot;

public partial class SlimeSpawner : Node2D
{
    [Export] private PackedScene _slimePackedScene;

	private float XSpawnPosition = 120;
    private float YSpawnPosition = 90;

    private float _randomTimerMin = 1f;
    private float _randomTimerMax = 2f;

    private float _timer = 1f;

    public override void _Process(double delta)
    {
        _timer -= (float)delta;
        if (_timer <= 0)
        {
            _timer = StaticHelperClass.GetFloatBetween(_randomTimerMin, _randomTimerMax);

            // Spawn slime
            SpawnSlime();
        }
    }

    private void SpawnSlime()
    {
        var slimeInstance = (Slime)_slimePackedScene.Instantiate();

        var randomXSpawnPosGlobal = StaticHelperClass.GetFloatBetween(-XSpawnPosition, XSpawnPosition);
        var randomYSpawnPosGlobal = StaticHelperClass.GetFloatBetween(-YSpawnPosition, YSpawnPosition);

        var spawnPos = new Vector2(randomXSpawnPosGlobal, randomYSpawnPosGlobal);

        slimeInstance.OnSpawn(spawnPos);

        GetTree().Root.GetNode<Node>("Game/Render/").AddChild(slimeInstance);
    }
}
