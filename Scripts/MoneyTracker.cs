using Godot;
using System;

public partial class MoneyTracker : Label
{
	Game game;
	bool twistLeft = true;
	[Export]
	float untwistSpeed = 10.0f;
	[Export]
	float unzoomSpeed = 10.0f;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		game = (Game)GetTree().Root.GetChild(0);
		game.GetAppliance().ApplianceClicked += OnApplianceClicked;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		Text = "Money: $" + GameUtils.TruncateNumber(game.GetMoney());
		OffsetTransformRotation = (float)Mathf.Lerp(OffsetTransformRotation, 0.0f, untwistSpeed * delta);
		Vector2 offsetScale = OffsetTransformScale;
		offsetScale.X = (float)Mathf.Lerp(offsetScale.X, 1.0f, unzoomSpeed * delta);
		offsetScale.Y = (float)Mathf.Lerp(offsetScale.Y, 1.0f, unzoomSpeed * delta);
		OffsetTransformScale = offsetScale;
	}

	public void OnApplianceClicked()
	{
		if (twistLeft)
		{
			OffsetTransformRotation = Mathf.DegToRad(-15.0f);
		}
		else
		{
			OffsetTransformRotation = Mathf.DegToRad(15.0f);
		}
		OffsetTransformScale = Vector2.One * 1.5f;
		twistLeft = !twistLeft;
	}
}
