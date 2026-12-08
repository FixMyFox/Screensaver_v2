using Godot;

public partial class StormCloud : Cloud
{
	private AnimatedSprite2D _lightning;
	private Timer _lightningTimer;

	public override void _Ready()
	{
		base._Ready();//базовый метод
		Texture = GD.Load<Texture2D>("res://Assets/Textures/Clouds/storm_cloud.png");
		_lightning = GetNode<AnimatedSprite2D>("Lightning");

		//таймер для молнии
		_lightningTimer = new Timer();
		_lightningTimer.WaitTime = 1.0f; //интервал между молниями
		_lightningTimer.Timeout += OnLightningTimerTimeout;
		AddChild(_lightningTimer);
		_lightningTimer.Start();
		_lightning.Visible = false;
	}

	private void OnLightningTimerTimeout()
	{
		//появление молнии с вероятностью 20%
		if (GD.Randf() < 0.2f)
		{
			ShowLightning();
		}
	}

	private void ShowLightning()
	{
		_lightning.Visible = true;
		_lightning.Play("default");
		//таймер для скрытия молнии
		var hideTimer = new Timer();
		hideTimer.WaitTime = 0.96f; //длительность анимации
		hideTimer.Timeout += () => _lightning.Visible = false;
		hideTimer.OneShot = true;
		AddChild(hideTimer);
		hideTimer.Start();
	}
}
