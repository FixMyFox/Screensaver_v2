using Godot;
public partial class FallingStar : Node2D
{
	//скорость падения звезды
	private float _speed = 800.0f; 
	private Vector2 _direction;

	public override void _Ready()
	{
		_direction = new Vector2(1, 1).Normalized();
	}

	public override void _Process(double delta)
	{
		//двигаем звезду по диагонали
		Position += _direction * _speed * (float)delta;

		//звезда вышла за пределы экрана
		if (Position.Y > GetViewportRect().Size.Y || Position.X > GetViewportRect().Size.X)
		{
			QueueFree();
		}
	}
}
