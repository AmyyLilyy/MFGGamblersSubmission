using Godot;
using System;

[GlobalClass]
public partial class CommentaryTextComponent : Node
{
    [Export]
    Label commentaryLabel;
    [Export]
    float alphaSpeed = 10.0f;
    float targetAlpha = 0.0f;

    public override void _Ready()
    {
        if (!OS.HasFeature("web"))
            DisplayCommentary("You can press F11 to toggle fullscreen!", 10.0f);
    }

    public override void _Process(double delta)
    {
        Color mod = commentaryLabel.Modulate;
        mod.A = (float)Mathf.Lerp(mod.A, targetAlpha / 255.0f, delta * alphaSpeed);
        commentaryLabel.Modulate = mod;
    }

    public void DisplayCommentary(string text, float length)
    {
        Timer commentaryTimer = new Timer();
        AddChild(commentaryTimer);
        commentaryTimer.WaitTime = length;
        targetAlpha = 255.0f;
        commentaryLabel.Text = text;
        commentaryTimer.Timeout += () => {
            OnCommentaryTimeout();
            commentaryTimer.QueueFree();
        };
        commentaryTimer.Start();
    }

    public void OnCommentaryTimeout()
    {
        targetAlpha = 0.0f;
    }

    public bool IsCommentaryFinished()
    {
        return commentaryLabel.Modulate.A <= 0.01f;
    }
}
