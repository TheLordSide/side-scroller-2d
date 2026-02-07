using Godot;
using System;

public partial class MovingEnemy : CharacterBody2D
{
	private bool hasCollided = false;
	Vector2 velocity = new Vector2(150, 0);
	
	public override void _PhysicsProcess(double delta)
	{
		var collision = MoveAndCollide(velocity * (float)delta);
		
		if (collision != null)
		{
			// Inverser seulement la direction horizontale
			velocity.X = -velocity.X;
			velocity.Y = 0; // ← Forcer Y à rester à 0
		}
	}
	
	public void _on_area_2d_body_entered(Node2D body)
	{
		if(body is PlayerScript && !hasCollided)
		{
			hasCollided = true;
			GD.Print("Game Over !");
			
			GameManager.Instance.PlayerDead();
		}
	}
}
