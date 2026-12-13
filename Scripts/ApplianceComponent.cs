using Godot;
using System;

public enum ApplianceType
{
	PAN,
	OVEN,
	BAKINGMACHINE,
	COALPOWERPLANT,
	PACIFICWATERPLANT,
	EARTHCORE
}

[GlobalClass]
public partial class ApplianceComponent : Node2D
{
	[Export]
	Godot.Collections.Array<int> upgradePrices;
	[Export]
	Godot.Collections.Array<Texture2D> applianceTextures;
    [Export]
    Godot.Collections.Array<string> applianceDescriptions;
	[Export]
	Sprite2D texture;
	[Export]
	private float rotationSpeed;
	[Signal]
	public delegate void ApplianceChangedEventHandler(int newType);
	[Signal]
	public delegate void ApplianceClickedEventHandler();
	Vector2 regularTextureScale;
	ApplianceType applianceType;
	Node2D parent;
	[Export]
	StaticBody2D body;
	[Export]
	AudioStreamPlayer2D comboStreamPlayer;
	[Export]
	Timer comboTimer;
	int comboCount = 0;
	bool mouseHovering = false;
	bool mouseClicked = false;
	Game game;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		applianceType = ApplianceType.PAN;
		parent = (Node2D)GetParent();
		regularTextureScale = texture.Scale;
		body.MouseEntered += OnMouseEntered;
		body.MouseExited += OnMouseExited;
		game = (Game)GetTree().Root.GetChild(0);
		comboTimer.Timeout += OnComboFinished;
		ApplianceChanged += OnApplianceChanged;

		if (upgradePrices.Count != applianceTextures.Count - 1)
			GD.PrintErr("Size of array UpgradePrices VS size of array ApplianceTextures is invalid! This could cause unexpected behavior!");
        if (applianceDescriptions.Count != applianceTextures.Count)
            GD.PrintErr("Size of array ApplianceDescriptions VS size of array ApplianceTextures is invalid! This could cause unexpected behavior!");
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
		texture.RotationDegrees = 15.0f * Mathf.Sin(Time.GetTicksMsec() * (rotationSpeed/100.0f));
		Vector2 scale = texture.Scale;
		Vector2 targetScale;
		if (mouseHovering)
		{
			targetScale = regularTextureScale * 0.8f;
			
		}
		else
		{
			targetScale = regularTextureScale;
		}
		mouseClicked = Input.IsMouseButtonPressed(MouseButton.Left);
		targetScale *= mouseClicked && mouseHovering ? 0.9f : 1.0f;
		scale.X = (float)Mathf.Lerp(scale.X, targetScale.X, delta * 10.0f);
		scale.Y = (float)Mathf.Lerp(scale.Y, targetScale.Y, delta * 10.0f);
		texture.Scale = scale;

		if (Input.IsActionJustPressed("click") && mouseHovering)
		{
			game.GiveMoneyExponentiated(1);
			if (comboCount < 10)
			{
				comboStreamPlayer.PitchScale = 1.0f + (comboCount / 10.0f);
			}
			else
			{
				comboStreamPlayer.PitchScale = 2.0f;
			}
			comboStreamPlayer.Play();
			comboCount++;
			comboTimer.Start();
			EmitSignal(SignalName.ApplianceClicked);
		}
	}

	public void UpgradeAppliance()
	{
		if (applianceType != ApplianceType.EARTHCORE)
			applianceType++;
		EmitSignal(SignalName.ApplianceChanged, (int)applianceType);
	}

	public int GetUpgradeCost(ApplianceType appliance)
	{
		if (appliance == ApplianceType.EARTHCORE)
			return int.MaxValue;
		return upgradePrices[(int)appliance];
	}

	public void AttemptApplianceUpgrade()
	{
		bool upgradeBought = game.AttemptPurchase(GetUpgradeCost(applianceType));
		if (upgradeBought)
			UpgradeAppliance();
	}

	public ApplianceType GetApplianceType()
	{
		return applianceType;
	}

	public string GetApplianceTypeAsString(ApplianceType applianceType)
	{
        return applianceType switch
        {
            ApplianceType.PAN => "Pan",
            ApplianceType.OVEN => "Oven",
            ApplianceType.BAKINGMACHINE => "Baking Machine",
            ApplianceType.COALPOWERPLANT => "Coal Power Plant",
            ApplianceType.PACIFICWATERPLANT => "Pacific Water Plant",
            ApplianceType.EARTHCORE => "The Earth's Core",
            _ => applianceType.ToString(),
        };
    }

    public string GetApplianceDescription(ApplianceType applianceType)
    {
        return applianceDescriptions[(int)applianceType];
    }

	public void OnMouseEntered()
	{
		mouseHovering = true;
	}

	public void OnMouseExited()
	{
		mouseHovering = false;
	}

	public void OnComboFinished()
	{
		comboCount = 0;
	}

	public void OnApplianceChanged(int newType)
	{
		texture.Texture = applianceTextures[newType];
		// I did not think the pan texture through
		if (newType != 0)
		{
			parent.RotationDegrees = 0;
		}
		else
		{
			parent.RotationDegrees = -90;
		}
	}

	public float GetCurrentExponentiator()
	{
		return applianceType switch
        {
            ApplianceType.PAN => 1,
            ApplianceType.OVEN => 1.25f,
            ApplianceType.BAKINGMACHINE => 1.33f,
            ApplianceType.COALPOWERPLANT => 1.5f,
            ApplianceType.PACIFICWATERPLANT => 1.75f,
            ApplianceType.EARTHCORE => 0.0f,
            _ => 0.0f,
        };
	}

	public StaticBody2D GetBody()
	{
		return body;
	}
}
