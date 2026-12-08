using Godot;

public partial class RegularCloud : Cloud
{
	public override void _Ready()
	{
		base._Ready(); //базовый метод
		Texture = GD.Load<Texture2D>("res://Assets/Textures/Clouds/regular_cloud.png");
	}
}
