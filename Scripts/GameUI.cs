using Godot;
using System;

public partial class GameUI : Control
{
    [Export]
    MoneyTracker moneyTracker;
	[Export]
	VBoxContainer makerButtonContainer;
	[Export]
	CommentaryTextComponent commentaryTextComponent;
    [Export]
    ApplianceUpgradeButton applianceUpgradeButton;
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
	}

    public MoneyTracker GetMoneyTracker()
    {
        return moneyTracker;
    }

    public ScrollContainer GetMakerButtonContainer()
    {
        return (ScrollContainer)makerButtonContainer.GetParent();
    }

	public CommentaryTextComponent GetCommentaryTextComponent()
	{
		return commentaryTextComponent;
	}

    public ApplianceUpgradeButton GetApplianceUpgradeButton()
    {
        return applianceUpgradeButton;
    }

	public void RegisterMoneyMaker(MoneyMaker moneyMaker)
	{
        MoneyMakerButton makerButton = new MoneyMakerButton();
		makerButton.ProvideMoneyMaker(moneyMaker);
        makerButtonContainer.AddChild(makerButton);
	}
}
