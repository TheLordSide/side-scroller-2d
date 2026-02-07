using Godot;
using System;

public partial class StaticEnemy : Sprite2D
{
	private bool hasCollided = false;
	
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
