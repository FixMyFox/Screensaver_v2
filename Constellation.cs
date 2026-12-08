using Godot;
using System;

public partial class Constellation : Node2D
{
	private Sprite2D _constellationSprite;
	private float _alpha = 1.0f;
	private bool _fadingOut = true;
	private float _speed = 50.0f; // Скорость движения созвездия

	public override void _Ready()
	{
		_constellationSprite = GetNode<Sprite2D>("Sprite2D");
		_constellationSprite.Modulate = new Color(1, 1, 1, _alpha);
	}

	public override void _Process(double delta)
	{
		//движение созвездия
		Position = new Vector2(Position.X + _speed * (float)delta, Position.Y);

		//мерцание
		if (_fadingOut)
		{
			_alpha -= 0.01f;
			if (_alpha <= 0.5f)
				_fadingOut = false;
		}
		else
		{
			_alpha += 0.01f;
			if (_alpha >= 1.0f)
				_fadingOut = true;
		}

		_constellationSprite.Modulate = new Color(1, 1, 1, _alpha);
	}
}
