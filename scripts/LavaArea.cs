using Godot;
using System;

public partial class LavaArea : Area2D
{
	private void _on_body_entered(Node body)
	{
		if(body is PlayerScript)
		{
			GameManager.Instance.StopTimer();
			GetTree().CallDeferred(
				"change_scene_to_file",
				"res://menu/death_menu.tscn"
			);
		}
	}
}
