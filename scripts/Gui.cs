using Godot;
using System;

public partial class Gui : CanvasLayer
{
	Label label;
	
	public override void _Ready()
	{
		label = GetNode("Label") as Label;
		label.Text = "0";
	}
	
	public void ChangeVal(int val) 
	{
		label.Text = val.ToString();
	}
}
