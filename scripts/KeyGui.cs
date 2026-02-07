using Godot;

public partial class KeyGui : CanvasLayer
{
	[Export] private NodePath labelPath;
	private Label label;

	public override void _Ready()
	{
		label = GetNode<Label>(labelPath);
		label.Text = "0";
	}

	public void ChangeKeyVal(int keyCount)
	{
		label.Text = keyCount.ToString();
	}
}
