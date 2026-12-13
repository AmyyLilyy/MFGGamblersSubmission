using Godot;
using System;

[GlobalClass]
public partial class MoneyMaker : Resource
{
    [Export]
    private string name;
    [Export]
    private string description;
    /// <summary>
    /// Worth is the amount of money made by a unit every second
    /// </summary>
    [Export]
    private int worth;
    [Export]
    private int price;
    [Export]
    private Texture2D texture;
    [Export]
    public int Amount { get; set; }
    [Export]
    public ApplianceType UnlockAppliance { get; set; }

    public string GetMoneyMakerName()
    {
        return name;
    }

    public string GetMoneyMakerDescription()
    {
        return description;
    }

    public int GetMoneyWorth()
    {
        return worth;
    }

    public Texture2D GetTexture()
    {
        return texture;
    }

    public void AddUnit()
    {
        Amount++;
    }

    public int GetPrice()
    {
        return (int)Mathf.Pow(Mathf.Sqrt(price) + Amount * Amount, 2);
    }
}
