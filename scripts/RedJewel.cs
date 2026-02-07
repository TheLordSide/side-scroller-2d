using Godot;
using System;

public partial class RedJewel : Sprite2D
{	
	public void _on_area_2d_body_entered(Node2D body)
	{
		if(body is PlayerScript)
		{
			(body as PlayerScript).AddCoin(); // ← SIMPLIFIÉ : un seul appel !
			QueueFree();
		}
	}
}
