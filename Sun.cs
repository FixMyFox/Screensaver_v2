using Godot;

public partial class Sun : AnimatedSprite2D
{
	public override void _Ready()
	{
		//анимация idle
		Play("idle"); 
	}
}
