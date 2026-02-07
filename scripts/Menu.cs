using Godot;
using System;

public partial class Menu : CanvasLayer
{
	private void _on_btnplay_pressed(){
		GetTree().ChangeSceneToFile("res://scenes/level_1.tscn");
	}
	
	private void _on_btnquit_pressed(){
		GetTree().Quit();
	}
	
	private void _on_btnoptions_pressed(){
		GetTree().ChangeSceneToFile("res://menu/option_menu.tscn");
	}
}
