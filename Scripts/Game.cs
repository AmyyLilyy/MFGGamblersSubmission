using Godot;
using System;
using System.Collections.Generic;

public enum GameState
{
    PLAYING,
    END
};

public partial class Game : Node2D
{
	private float money;
    Random rand;
	[Export]
	public Godot.Collections.Array<MoneyMaker> moneyMakers;
    [Export]
    public Godot.Collections.Array<string> monologue;
	[Export]
	GameUI ui;
	[Export]
	AudioStreamPlayer2D audioStreamPlayer;
    [Export]
    AudioStreamPlayer musicPlayer;
    [Export]
    AudioStream tweakSound;
	[Export]
	AudioStream acceptSound;
	[Export]
	AudioStream bwompSound;
	ApplianceComponent applianceComponent = null;
    [Export]
    ParticleProcessMaterial moneyMakerParticleMat;
    [Export]
    ColorRect shaderRect;
    [Export]
    ShaderMaterial vignetteMaterial;
    [Export]
    ShaderMaterial glitchMaterial;
    [Export]
    ShaderMaterial opaqueMaterial;
    [Export]
    float particleFreeTime = 2.0f;
    [Export]
    int particleAmount = 1;
    [Export]
    Sprite2D dunDunSprite;
    [Export]
    float dunDunRotationSpeed = 10.0f;
    GameState state;
    [Signal]
    public delegate void OnGameStateChangedEventHandler(int newState);
    Timer endTimer;
    int endMonologueState = 0;
    // Every money maker that has at least been bought once
    List<MoneyMaker> boughtMoneyMakers = new List<MoneyMaker>();
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		money = 0.0f;
		/*foreach (MoneyMaker moneyMaker in moneyMakers)
		{
			ui.RegisterMoneyMaker(moneyMaker);
		}*/
        RegisterRelevantMoneyMakers(ApplianceType.PAN);
		// This is so stupid but I'm too lazy to come up with a better way
		applianceComponent = GetChild(0).GetChild<ApplianceComponent>(0);
        applianceComponent.ApplianceChanged += OnApplianceUpgrade;
        rand = new Random();
        applianceComponent.ApplianceClicked += EmitMoneyMakerParticle;
        UpdateApplianceUpgradeDescription();
        state = GameState.PLAYING;
        OnGameStateChanged += OnStateChanged;
	}

	// Called every frame. 'delta' is the elapsed time since the previous frame.
	public override void _Process(double delta)
	{
        if (state == GameState.PLAYING)
        {
		    CalculateMoney(delta);
            dunDunSprite.Rotation += dunDunRotationSpeed * (float)delta;
        }
        else if (state == GameState.END)
        {
            CommentaryTextComponent commentary = ui.GetCommentaryTextComponent();
            if (commentary.IsCommentaryFinished() && endMonologueState < monologue.Count)
            {
                ui.GetCommentaryTextComponent().DisplayCommentary(monologue[endMonologueState], 5.0f);
                endMonologueState++;
            }
        }
        if (Input.IsActionJustPressed("fullscreentoggle"))
        {
            DisplayServer.WindowMode mode = DisplayServer.WindowGetMode();
            bool fullscreen = mode == DisplayServer.WindowMode.ExclusiveFullscreen || mode == DisplayServer.WindowMode.Fullscreen;
            DisplayServer.WindowSetMode(fullscreen ? DisplayServer.WindowMode.Windowed : DisplayServer.WindowMode.ExclusiveFullscreen);
        }
	}

    void EmitMoneyMakerParticle()
    {
        if (boughtMoneyMakers.Count == 0)
            return;
        SelfFreeingParticle particle = new SelfFreeingParticle(particleFreeTime, moneyMakerParticleMat, boughtMoneyMakers[rand.Next() % boughtMoneyMakers.Count].GetTexture());
        particle.Position = GetLocalMousePosition();
        particle.Lifetime = particleFreeTime;
        AddChild(particle);
        particle.Amount = particleAmount;
        particle.OneShot = true;
        particle.Emitting = true;
    }

	public void AttemptBuyUnit(MoneyMaker moneyMaker)
	{
		foreach (MoneyMaker maker in moneyMakers)
		{
			if (moneyMaker == maker)
			{
				bool purchaseSuccessful = TakeMoney(maker.GetPrice());
				if (purchaseSuccessful)
				{
                    if (maker.Amount == 0)
                        boughtMoneyMakers.Add(maker);
					audioStreamPlayer.Stream = acceptSound;
					maker.AddUnit();
				}
				else
					audioStreamPlayer.Stream = bwompSound;
				audioStreamPlayer.Play();
			}
		}
	}

	public bool AttemptPurchase(int price)
	{
		bool purchaseSuccessful = TakeMoney(price);
		if (purchaseSuccessful)
			audioStreamPlayer.Stream = acceptSound;
		else
			audioStreamPlayer.Stream = bwompSound;
		audioStreamPlayer.Play();
		return purchaseSuccessful;
	}

	public bool TakeMoney(int amount)
	{
		if (Mathf.Floor(money) - amount < 0)
			return false;
		money -= amount;
		return true;
	}

	public void GiveMoney(int amount)
	{
		money += amount;
	}

	public void GiveMoneyExponentiated(int amount)
	{
		// As we all know: 1 to the power of 1.25 equals 1.25, do not let these programming languages lie to you
		if (amount != 1)
			money += Mathf.Pow(amount, applianceComponent.GetCurrentExponentiator());
		else
			money += applianceComponent.GetCurrentExponentiator();
	}

	public long GetMoney()
	{
		return (long)Mathf.Floor(money);
	}

	private void CalculateMoney(double delta)
	{
		foreach (MoneyMaker moneyMaker in moneyMakers)
		{
			money += Mathf.Pow(moneyMaker.GetMoneyWorth() * moneyMaker.Amount, applianceComponent.GetCurrentExponentiator()) * (float)delta;
		}
	}

	public GameUI GetUI()
	{
		return ui;
	}

	public ApplianceComponent GetAppliance()
	{
		if (applianceComponent is null)
			return GetChild(0).GetChild<ApplianceComponent>(0);
		else
			return applianceComponent;
	}

    public void OnApplianceUpgrade(int newAppliance)
    {
        UpdateApplianceUpgradeDescription();
        ApplianceType appliance = (ApplianceType)newAppliance;
        RegisterRelevantMoneyMakers(appliance);
        switch (appliance)
        {
        case ApplianceType.OVEN:
            ui.GetCommentaryTextComponent().DisplayCommentary("Your cooking business is doing well!", 5.0f);
        break;
        case ApplianceType.BAKINGMACHINE:
            ui.GetCommentaryTextComponent().DisplayCommentary("What?", 5.0f);
            musicPlayer.PitchScale = 0.95f;
        break;
        case ApplianceType.COALPOWERPLANT:
            ui.GetCommentaryTextComponent().DisplayCommentary("This is very dangerous for just cooking.", 5.0f);
            musicPlayer.PitchScale = 0.75f;
        break;
        case ApplianceType.PACIFICWATERPLANT:
            musicPlayer.PitchScale = 0.5f;
            ui.GetCommentaryTextComponent().DisplayCommentary("What is wrong with you? Stop. Please.", 5.0f);
        break;
        case ApplianceType.EARTHCORE:
            musicPlayer.Stop();
            musicPlayer.Stream = tweakSound;
            musicPlayer.Play();
            SetShaderMaterial(glitchMaterial);
            endTimer = new Timer();
            AddChild(endTimer);
            endTimer.WaitTime = 5.0D;
            endTimer.Timeout += () => {
                state = GameState.END;
                EmitSignal(SignalName.OnGameStateChanged, (int)state);
                endTimer.QueueFree();
            };
            endTimer.Start();
        break;
        }
    }

    public void UpdateApplianceUpgradeDescription()
    {
        if (applianceComponent.GetApplianceType() == ApplianceType.EARTHCORE)
        {
            ui.GetApplianceUpgradeButton().TooltipText = applianceComponent.GetApplianceDescription(ApplianceType.EARTHCORE);
            return;
        }
        ui.GetApplianceUpgradeButton().TooltipText = applianceComponent.GetApplianceDescription(applianceComponent.GetApplianceType() + 1);
    }
    
    public void SetShaderMaterial(ShaderMaterial shaderMaterial)
    {
        shaderRect.Material = shaderMaterial;
    }

    public void RegisterRelevantMoneyMakers(ApplianceType type)
    {
        foreach (MoneyMaker moneyMaker in moneyMakers)
		{
            if (moneyMaker.UnlockAppliance == type)
			    ui.RegisterMoneyMaker(moneyMaker);
		}
    }

    public void OnStateChanged(int newState)
    {
        GameState newGameState = (GameState)newState;
        switch (newGameState)
        {
        case GameState.PLAYING:
        break;
        case GameState.END:
            SetShaderMaterial(opaqueMaterial);
            applianceComponent.GetParent().QueueFree();
            RenderingServer.SetDefaultClearColor(Color.Color8(0,0,0,255));
            musicPlayer.Stop();
            ui.GetMoneyTracker().Visible = false;
            ui.GetMakerButtonContainer().Visible = false;
            dunDunSprite.Visible = false;
        break;
        }
    }
}
