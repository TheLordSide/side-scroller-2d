using Godot;
using System;

public partial class PlayerScript : CharacterBody2D
{
	//constances
	public const float Speed = 300.0f;
	public const float JumpVelocity = -600.0f;
	
	//variables
	private AnimatedSprite2D AnimatedSprite;
	public int coins = 0;
	public int keys = 0;
	private Gui gui;
	private KeyGui keygui;
	private AudioStream coinSound;
	private AudioStream jumpSound;
	private AudioStreamPlayer2D audioPlayer;
	
	// recuperation de la gravite de les options
	public float gravity = ProjectSettings.GetSetting("physics/2d/default_gravity").AsSingle();
	
	public override void _Ready()
	{
		AnimatedSprite = GetNode<AnimatedSprite2D>("AnimatedSprite2D");
		gui = GetNode<Gui>("Camera2D/GUI");
		keygui = GetNode<KeyGui>("Camera2D/KeyGui");
		audioPlayer = GetNode<AudioStreamPlayer2D>("AudioStreamPlayer2D");
		coinSound = GD.Load("res://sounds/coin01.wav") as AudioStream;
		jumpSound = GD.Load("res://sounds/jump01.wav") as AudioStream;
		GameManager.Instance.ResetLevelStats();
		GameManager.Instance.StartTimer();
	}
	
	public void PlaySound(AudioStream sound)
	{
		audioPlayer.Stream = sound;
		audioPlayer.Play();
	}
	
	public void AddCoin()
	{
		PlaySound(coinSound);
		coins++;
		
		GameManager.Instance.CoinsCollected = coins;
		GD.Print("Nombre de pierre: " + coins);
		gui.ChangeVal(coins);
	
		if (coins == 10 && keys == 0) 
			{
				keys = 1;
				GD.Print("Vous avez gagné une clé!");
				keygui.ChangeKeyVal(keys);
			}
	}
	
	public override void _PhysicsProcess(double delta)
	{
		Vector2 velocity = Velocity;
		
		// stocker la valeur de la direction
		Vector2 direction = Input.GetVector(
			"ui_left","ui_right","ui_up","ui_down"
		);
		
		// Pour ouvrir le menu
		if (Input.IsActionJustPressed("ui_cancel"))
		{	
			GameManager.Instance.StopTimer();
			GetTree().CallDeferred(
				"change_scene_to_file",
				"res://menu/menu.tscn"
			);
			return; // ← Ajouter juste ça
		}
		// Pour appliquer la gravite quand one touche pas le sol
		if (!IsOnFloor())
		{
			velocity.Y += gravity * (float) delta;
			AnimatedSprite.Play("jump");
		}
		
		if (Input.IsActionJustPressed("ui_accept") && IsOnFloor())
		{
			velocity.Y = JumpVelocity;
			AnimatedSprite.Play("jump");
			PlaySound(jumpSound);
		}
		
		
		
		//test des directions
		if(direction != Vector2.Zero)
		{
			velocity.X = direction.X * Speed;
		
			if (IsOnFloor())
			{
				AnimatedSprite.Play("walk");
			}
			
			if (direction.X > 0)
			{
				AnimatedSprite.FlipH = false;
			}
			else
			{
				AnimatedSprite.FlipH = true;
			}
		}
		else
		{
			velocity.X = Mathf.MoveToward(Velocity.X, 0, Speed);
			if (IsOnFloor())
			{
				AnimatedSprite.Play("idle");
			}
		}
		
		//on applique le mouvement
		Velocity = velocity;
		MoveAndSlide();
	}
}
