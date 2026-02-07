using Godot;
using System;

public partial class DeathMenu : CanvasLayer
{
		private void _on_btnquit_pressed(){
		GetTree().Quit();
	}
}
