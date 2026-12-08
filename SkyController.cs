using Godot;
using System;
using System.Collections.Generic;
public partial class SkyController : ColorRect
{
	//сцены созвездий
	private List<PackedScene> _constellationScenes = new List<PackedScene>();
	private Constellation _currentConstellation;
	private Random _random = new Random();
	//цвета для дня и ночи
	private Color dayColor = new Color(0.529f, 0.808f, 0.922f); // Голубой
	private Color nightColor = new Color(0.047f, 0.051f, 0.188f); // Темно-синий
	//сцены облаков
	[Export] private PackedScene _regularCloudScene;
	[Export] private PackedScene _stormCloudScene;
	//сцены светил
	[Export] private PackedScene _sunScene;
	[Export] private PackedScene _moonScene;
	//сцена падающей звезды
	private PackedScene _fallingStarScene;
	private Sun _sun;
	private Moon _moon;
	//флаг, указывающий, что время было выбрано
	private bool _timeSelected = false;
	//уровень облачности (от 0 до 1)
	private float _cloudiness = 0.5f; 
	private Timer _cloudSpawnTimer;
	// Время суток (в секундах)
	private float currentTime = 0.0f;
	// Длительность фаз (в секундах)
	//длительность дня (тики)
	private float dayDuration = 40.0f; 
	//длительность ночи
	private float nightDuration = 40.0f; 
	//длительность перехода
	private float transitionDuration = 15.0f; 
	//текущая фаза
	private enum Phase { Day, Night, Dawn, Dusk }
	private Phase currentPhase = Phase.Day;
	//ссылка на окно выбора времени суток
	private TimeSelectionPopup timeSelectionPopup;
	
	public override void _Ready()
	{
		GetTree().Root.TransparentBg = true;
		var window = GetWindow();
		//загрузка окна выбора времени суток
		timeSelectionPopup = GD.Load<PackedScene>("res://TimeSelectionPopup.tscn").Instantiate<TimeSelectionPopup>();
		AddChild(timeSelectionPopup);
		_fallingStarScene = ResourceLoader.Load<PackedScene>("res://FallingStar.tscn");
		//сигнал выбора времени суток
		timeSelectionPopup.TimeSelected += OnTimeSelected;
		//облака
		_regularCloudScene = GD.Load<PackedScene>("res://RegularCloudParticles.tscn");
		_stormCloudScene = GD.Load<PackedScene>("res://StormCloudParticles.tscn");
		_sunScene = GD.Load<PackedScene>("res://Sun.tscn");
		_moonScene = GD.Load<PackedScene>("res://Moon.tscn");
		//окно+
		timeSelectionPopup.PopupCentered();
		_cloudSpawnTimer = new Timer();
		_cloudSpawnTimer.WaitTime = 1.0f; //интервал генерации облаков
		_cloudSpawnTimer.Timeout += OnCloudSpawnTimerTimeout;
		AddChild(_cloudSpawnTimer);
		_cloudSpawnTimer.Start();
		//сцены назначены?
		if (_sunScene == null || _moonScene == null)
		{
			GD.PrintErr("Сцены для солнца и луны не назначены!");
			return;
		}
		//экземпляры солнца и луны
		_sun = _sunScene.Instantiate<Sun>();
		_moon = _moonScene.Instantiate<Moon>();
		//на сцену
		AddChild(_sun);
		AddChild(_moon);
		timeSelectionPopup.TimeSelected += OnTimeSelected;
		_constellationScenes.Add(ResourceLoader.Load<PackedScene>("res://Constellation1.tscn"));
		_constellationScenes.Add(ResourceLoader.Load<PackedScene>("res://Constellation2.tscn"));
		_constellationScenes.Add(ResourceLoader.Load<PackedScene>("res://Constellation3.tscn"));
		_constellationScenes.Add(ResourceLoader.Load<PackedScene>("res://Constellation4.tscn"));
		_constellationScenes.Add(ResourceLoader.Load<PackedScene>("res://Constellation5.tscn"));
		//выбор случайного созвездия
		SelectRandomConstellation();
	}
	private void SelectRandomConstellation()
	{
		int index = _random.Next(_constellationScenes.Count);
		_currentConstellation = _constellationScenes[index].Instantiate<Constellation>();
		AddChild(_currentConstellation);
		//начальная позиция созвездия
		_currentConstellation.Position = new Vector2(-128, GetViewportRect().Size.Y / 2);
	}
	private void OnCloudSpawnTimerTimeout()
	{
		//генерация облаков
		if (GD.Randf() < _cloudiness)
		{
			SpawnCloud();
		}
	}
	private void InitializeSunAndMoon()
{
	float viewportWidth = GetViewportRect().Size.X;
	float viewportHeight = GetViewportRect().Size.Y;
	//видимость
	_sun.Visible = false;
	_moon.Visible = false;
	//последние позиции
}
		private void OnTimeSelected(float startTime)
{
	//начальное время
	currentTime = startTime;
	//солнце и луна
	InitializeSunAndMoon();
	//время выбрано
	_timeSelected = true;
}
	private void SpawnCloud()
{
	//сцены назначены?
	if (_regularCloudScene == null || _stormCloudScene == null)
	{
		GD.PrintErr("Сцены для облаков не назначены!");
		return;
	}

	//тип облака (грозовых меньше)
	PackedScene cloudScene = GD.Randf() < 0.2f ? _stormCloudScene : _regularCloudScene;
	//создаем облако
	Cloud cloud = cloudScene.Instantiate<Cloud>();
	AddChild(cloud);
	//начальная позиция облака
	cloud.Position = new Vector2(
		(float)(GetViewportRect().Size.X + 100),
		(float)GD.RandRange(50, GetViewportRect().Size.Y - 50)
	);

	//количество частиц в зависимости от уровня облачности
	cloud.Amount = (int)(_cloudiness * 100);
}
	private Vector2 lastSunPosition;
	private Vector2 lastMoonPosition;

private void UpdateSunAndMoonPositions()
{
	float viewportWidth = GetViewportRect().Size.X;
	float viewportHeight = GetViewportRect().Size.Y;
	//центр экрана по вертикали
	float centerY = viewportHeight / 2;
	//высота, на которой будут двигаться солнце и луна
	float sunY = centerY - viewportHeight * 0.2f;
	float moonY = centerY + viewportHeight * 0.2f;

	switch (currentPhase)
	{
		case Phase.Day:
		case Phase.Dawn:
			//солнце плывет
			_sun.Visible = true;
			_moon.Visible = false;
			//прогресс для солнца (от 0 до 1) в рамках дня и рассвета
			float sunPhaseDuration = dayDuration + transitionDuration;
			float sunProgress = currentTime / sunPhaseDuration;
			//ускорение прогресса
			sunProgress = Mathf.Clamp(sunProgress * 1.4f, 0, 1);
			//позиция солнца по X
			float sunX = Mathf.Lerp(-128, viewportWidth + 128, sunProgress);
			_sun.Position = new Vector2(sunX, sunY);
			lastSunPosition = _sun.Position;
			break;

		case Phase.Night:
		case Phase.Dusk:
			//луна плывет
			_sun.Visible = false;
			_moon.Visible = true;
			//прогресс для луны (от 0 до 1) в рамках ночи и заката
			float moonPhaseDuration = nightDuration + transitionDuration;
			float moonProgress = (currentTime - dayDuration - transitionDuration) / moonPhaseDuration;
			//ускорение прогресса
			moonProgress = Mathf.Clamp(moonProgress * 1.4f, 0, 1);
			//позиция луны по X
			float moonX = Mathf.Lerp(-128, viewportWidth + 128, moonProgress);
			_moon.Position = new Vector2(moonX, moonY);
			lastMoonPosition = _moon.Position;
			break;
	}
}

	private void UpdatePhase()
	{
		//время всего цикла
		float cycleDuration = dayDuration + nightDuration + 2 * transitionDuration;
		currentTime %= cycleDuration;
		//фаза суток
		if (currentTime < dayDuration)
		{
			currentPhase = Phase.Day;
		}
		else if (currentTime < dayDuration + transitionDuration)
		{
			currentPhase = Phase.Dusk;
		}
		else if (currentTime < dayDuration + transitionDuration + nightDuration)
		{
			currentPhase = Phase.Night;
		}
		else
		{
			currentPhase = Phase.Dawn;
		}
	}
	private void SpawnFallingStar()
{
	//экземпляр звезды
	var fallingStar = _fallingStarScene.Instantiate<Node2D>();
	//позиция звезды
	fallingStar.Position = new Vector2(new Random().Next(0, (int)GetViewportRect().Size.X), 0);
	AddChild(fallingStar);
}
	public void SetCloudiness(float cloudiness)
	{
		//облачность
		_cloudiness = Mathf.Clamp(cloudiness, 0.0f, 1.0f);
	}
	public override void _Process(double delta)
{
	//+время
	currentTime += (float)delta;
	if (currentPhase == Phase.Night)
		{
			//вероятность появления звезды (очень мала)
		if (new Random().NextDouble() < 0.001)
		{
			SpawnFallingStar();
		}

			//ночь и созвездие существует
			if (_currentConstellation != null)
			{
				//ускорение созвездия
				_currentConstellation.Position += new Vector2(113 * (float)delta, 0);

				//созвездие вышло за пределы экрана
				if (_currentConstellation.Position.X > GetViewportRect().Size.X + 128)
				{
					_currentConstellation.QueueFree();
					SelectRandomConstellation();
				}
			}
			else
			{
				//если созвездия нет
				SelectRandomConstellation();
			}
		}
		else
		{
			//если не ночь
			if (_currentConstellation != null)
			{
				_currentConstellation.QueueFree();
				_currentConstellation = null;
			}
		}
	UpdatePhase();
	//наличие звёзд
	if (_currentConstellation != null && _currentConstellation.Position.X > GetViewportRect().Size.X + 128)
		{
			//если созвездие вышло за пределы экрана
			_currentConstellation.QueueFree();
			SelectRandomConstellation();
		}
	//цвет неба в зависимости от фазы
	Color currentColor = CalculateSkyColor();
	this.Color = currentColor;
	//позиции солнца и луны
	UpdateSunAndMoonPositions();
}

	private Color CalculateSkyColor()
	{
		float transitionProgress;

		switch (currentPhase)
		{
			case Phase.Day:
				return dayColor;

			case Phase.Night:
				return nightColor;

			case Phase.Dusk:
				//переход от дня к ночи
				transitionProgress = (currentTime - dayDuration) / transitionDuration;
				return dayColor.Lerp(nightColor, transitionProgress);

			case Phase.Dawn:
				//переход от ночи к дню
				transitionProgress = (currentTime - (dayDuration + transitionDuration + nightDuration)) / transitionDuration;
				return nightColor.Lerp(dayColor, transitionProgress);
				
			default:
				return dayColor;
		}
	}
}
