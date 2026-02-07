using Godot;
using System;

public partial class InterLevel : CanvasLayer
{
	[Export] private NodePath dureeValeurPath;
	[Export] private NodePath gemsValeurPath;

	private Label dureeValeur;
	private Label gemsValeur;

	public override void _Ready()
	{
		dureeValeur = GetNode<Label>(dureeValeurPath);
		gemsValeur  = GetNode<Label>(gemsValeurPath);

		UpdateStats();
	}

	private void UpdateStats()
	{
		var gm = GameManager.Instance;

		dureeValeur.Text = $"Temps: {gm.GetFormattedTime()}";
		gemsValeur.Text  = $"Pièces: {gm.CoinsCollected}/{gm.TotalCoinsInLevel}";
	}

	private void _on_btnreplay_pressed()
	{
		GameManager.Instance.ResetLevelStats();
		GetTree().ChangeSceneToFile("res://scenes/level_1.tscn");
	}

	private void _on_btnquit_pressed()
	{
		GetTree().Quit();
	}
}
