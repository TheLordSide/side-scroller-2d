using Godot;
using System;

public partial class GameManager : Node
{
	// Instance singleton
	public static GameManager Instance { get; private set; }
	
	// Statistiques du niveau actuel
	public int CoinsCollected { get; set; } = 0;
	public float LevelTime { get; set; } = 0.0f;
	public int TotalCoinsInLevel { get; set; } = 10; // À ajuster selon le niveau
	
	private bool isTimerRunning = false;
	
	public override void _Ready()
	{
		Instance = this;
	}
	
	public override void _Process(double delta)
	{
		// Incrémenter le temps si le timer est actif
		if (isTimerRunning)
		{
			LevelTime += (float)delta;
		}
	}
	
	// Démarrer le chronomètre
	public void StartTimer()
	{
		isTimerRunning = true;
		LevelTime = 0.0f;
	}
	
	// Arrêter le chronomètre
	public void StopTimer()
	{
		isTimerRunning = false;
	}
	
	// Réinitialiser les stats du niveau
	public void ResetLevelStats()
	{
		CoinsCollected = 0;
		LevelTime = 0.0f;
		isTimerRunning = false;
	}
	
	public void PlayerDead()
	{
		GD.Print("Player dead! Resetting level...");
		
		// Arrêter le timer
		StopTimer();
		
		// Réinitialiser les stats du niveau
		ResetLevelStats();
		
		// Jouer un son de mort (optionnel)
		// AudioManager.Instance.PlaySound("player_death");
		
		// Recharger la scène après un petit délai pour voir l'animation/effet
		 // Changer de scène vers la scène de mort
		GetTree().CallDeferred(
				"change_scene_to_file",
				"res://menu/death_menu.tscn"
			);
	}

	
	// Formater le temps en MM:SS
	public string GetFormattedTime()
	{
		int minutes = (int)(LevelTime / 60);
		int seconds = (int)(LevelTime % 60);
		return $"{minutes:D2}:{seconds:D2}";
	}
	
}
