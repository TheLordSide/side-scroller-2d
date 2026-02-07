using Godot;
using System;

public partial class OptionMenu : CanvasLayer
{
	[Export] private NodePath master_slider;
	[Export] private NodePath music_slider;
	[Export] private NodePath sfx_slider;

	private HSlider masterSlider;
	private HSlider musicSlider;
	private HSlider sfxSlider;

	public override void _Ready()
	{
		masterSlider = GetNode<HSlider>(master_slider);
		musicSlider  = GetNode<HSlider>(music_slider);
		sfxSlider    = GetNode<HSlider>(sfx_slider);

		LoadCurrentValues();
	}

	public override void _Process(double delta)
	{
		// Retour au menu si on appuie sur "ui_cancel"
		if (Input.IsActionJustPressed("ui_cancel"))
		{
			GetTree().ChangeSceneToFile("res://menu/menu.tscn");
		}
	}

	private void LoadCurrentValues()
	{
		// Charger les valeurs actuelles depuis l'AudioManager
		masterSlider.Value = AudioManager.Instance.GetMasterVolume();
		musicSlider.Value  = AudioManager.Instance.GetMusicVolume();
		sfxSlider.Value    = AudioManager.Instance.GetSfxVolume();
	}

	private void _on_btnappliquer_pressed()
	{
		// Appliquer le volume uniquement au moment du clic
		AudioManager.Instance.SetMasterVolume((float)masterSlider.Value);
		AudioManager.Instance.SetMusicVolume((float)musicSlider.Value);
		AudioManager.Instance.SetSfxVolume((float)sfxSlider.Value);
		AudioManager.Instance.SaveVolumeSettings();
	}

	private void _on_btndefaut_pressed()
	{
		if (AudioManager.Instance != null)
		{
			var defaults = AudioManager.Instance.GetDefaultVolumes();

			// Mettre à jour les sliders
			masterSlider.Value = defaults.master;
			musicSlider.Value  = defaults.music;
			sfxSlider.Value    = defaults.sfx;
		}
	}

	private void _on_btnretour_pressed()
	{
		GetTree().ChangeSceneToFile("res://menu/menu.tscn");
	}
}
