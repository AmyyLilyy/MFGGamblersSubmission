using Godot;
using System;

public partial class MoneyMakerButton : Button
{
	Game game;
	private MoneyMaker moneyMaker = null;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		game = (Game)GetTree().Root.GetChild(0);
		CustomMinimumSize = new Vector2(96, 32);
		ExpandIcon = true;
		SizeFlagsHorizontal = SizeFlags.ShrinkEnd;
		Pressed += OnClicked;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

	public void ProvideMoneyMaker(MoneyMaker moneyMaker)
	{
		if (this.moneyMaker == null)
			this.moneyMaker = moneyMaker;
		Text = moneyMaker.GetMoneyMakerName() + "\n" + "$" + GameUtils.TruncateNumber(moneyMaker.GetPrice());
        Icon = moneyMaker.GetTexture();
        TooltipText = moneyMaker.GetMoneyMakerDescription();
	}

	public void OnClicked()
	{
		if (moneyMaker == null)
			return;
		game.AttemptBuyUnit(moneyMaker);
		Text = moneyMaker.GetMoneyMakerName() + "\n" + "$" + GameUtils.TruncateNumber(moneyMaker.GetPrice());
	}
}
