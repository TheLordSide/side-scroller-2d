using Godot;
using System;

public partial class Goal : Sprite2D
{
	public void _on_area_2d_body_entered(Node2D body)
	{
		if (body is PlayerScript)
		{
			GameManager.Instance.StopTimer();

			GetTree().CallDeferred(
				"change_scene_to_file",
				"res://menu/inter_level.tscn"
			);
		}
	}
}
