using Godot;

public partial class Moon : AnimatedSprite2D
{
	public override void _Ready()
	{
		//запуск анимации idle
		Play("idle"); 
	}
}
