using Godot;

public partial class TimeSelectionPopup : Window
{
	//сигнал для передачи времени суток
	[Signal]
	public delegate void TimeSelectedEventHandler(float startTime);

	//сигнал для передачи облачности
	[Signal]
	public delegate void CloudinessChangedEventHandler(float cloudiness);

	public override void _Ready()
	{
		Borderless = true;
		//кнопки к временам
		GetNode<Button>("VBoxContainer/DayButton").Pressed += OnDayButtonPressed;
		GetNode<Button>("VBoxContainer/NightButton").Pressed += OnNightButtonPressed;
		//ползунок к облакам
		GetNode<HSlider>("VBoxContainer/CloudinessSlider").ValueChanged += OnCloudinessSliderValueChanged;
	}
	
	//день
	private void OnDayButtonPressed()
	{
		EmitSignal(SignalName.TimeSelected, 0.0f); 
		Hide();
	}
	
	//ночь
	private void OnNightButtonPressed()
	{
		EmitSignal(SignalName.TimeSelected, 40.0f + 15.0f); 
		Hide();
	}

	private void OnCloudinessSliderValueChanged(double value)
	{
		//новое значением облачности
		float cloudiness = (float)(value / 100.0);
		EmitSignal(SignalName.CloudinessChanged, cloudiness);
	}
}
