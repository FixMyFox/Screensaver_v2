using Godot;

public partial class Cloud : GpuParticles2D
{
	//общие свойства для всех облаков
	[Export] public float Speed { get; set; } = 50.0f;
	[Export] public Vector2 Direction { get; set; } = new Vector2(-1, 0);

	public override void _Ready()
	{
		//настройка частиц
		Amount = 100;
		Lifetime = 10.0f;
		SpeedScale = Speed;

		//грави-откл
		if (ProcessMaterial is ParticleProcessMaterial material)
		{
			material.Gravity = Vector3.Zero;
		}
	}

	public override void _Process(double delta)
	{
		//движение облака
		Position += Direction * Speed * (float)delta;

		//размеры экрана
		var viewportRect = GetViewportRect();

		//если облако вышло за экран - бан
		if (Position.X + 100 < viewportRect.Position.X) //100 — это запас для ширины облака (не удалять!)
		{
			QueueFree();
		}
	}
}
