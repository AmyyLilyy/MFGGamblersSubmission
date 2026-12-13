using Godot;
using System;

[GlobalClass]
public partial class ApplianceUpgradeButton : Button
{
	Game game;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		game = (Game)GetTree().Root.GetChild(0);
		RefreshButtonText();
		Pressed += OnClicked;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void OnClicked()
	{
		ApplianceComponent appliance = game.GetAppliance();
		appliance.AttemptApplianceUpgrade();
		RefreshButtonText();
	}

	public void RefreshButtonText()
	{
		ApplianceComponent appliance = game.GetAppliance();
		if (appliance != null)
			Text = appliance.GetApplianceTypeAsString(appliance.GetApplianceType()+1) + "\n" + "Cost: $" + GameUtils.TruncateNumber(appliance.GetUpgradeCost(appliance.GetApplianceType()));
	}
}
