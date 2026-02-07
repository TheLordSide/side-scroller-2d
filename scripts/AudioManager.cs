using Godot;
using System;

public partial class AudioManager : Node
{
	// Singleton
	public static AudioManager Instance { get; private set; }
	
	// Références aux bus audio
	private int masterBusIndex;
	private int musicBusIndex;
	private int sfxBusIndex;
	
	public override void _Ready()
	{
		Instance = this;
		
		// Récupérer les index des bus
		masterBusIndex = AudioServer.GetBusIndex("Master");
		musicBusIndex = AudioServer.GetBusIndex("Music");
		sfxBusIndex = AudioServer.GetBusIndex("Sfx");
		
		// Charger les volumes sauvegardés
		LoadVolumeSettings();
	}
	
	// Définir le volume Master (0.0 à 1.0)
	public void SetMasterVolume(float volume)
	{
		float db = LinearToDb(volume);
		AudioServer.SetBusVolumeDb(masterBusIndex, db);
	}
	
	// Définir le volume Music
	public void SetMusicVolume(float volume)
	{
		float db = LinearToDb(volume);
		AudioServer.SetBusVolumeDb(musicBusIndex, db);
	}
	
	// Définir le volume Sfx
	public void SetSfxVolume(float volume)
	{
		float db = LinearToDb(volume);
		AudioServer.SetBusVolumeDb(sfxBusIndex, db);
	}
	
	// Convertir valeur linéaire (0-1) en décibels
	private float LinearToDb(float linear)
	{
		// Si volume à 0, mettre en silence complet
		if (linear <= 0.0f)
			return -80.0f; // Silence
		
		// Formule : 20 * log10(linear)
		return Mathf.LinearToDb(linear);
	}
	
	// Convertir décibels en valeur linéaire
	private float DbToLinear(float db)
	{
		if (db <= -80.0f)
			return 0.0f;
		
		return Mathf.DbToLinear(db);
	}
	
	// Obtenir le volume actuel (0-1)
	public float GetMasterVolume()
	{
		return DbToLinear(AudioServer.GetBusVolumeDb(masterBusIndex));
	}
	
	public float GetMusicVolume()
	{
		return DbToLinear(AudioServer.GetBusVolumeDb(musicBusIndex));
	}
	
	public float GetSfxVolume()
	{
		return DbToLinear(AudioServer.GetBusVolumeDb(sfxBusIndex));
	}
	
	// Valeurs par defaut
	public (float master, float music, float sfx) GetDefaultVolumes()
	{
		// Valeurs par défaut identiques à celles utilisées dans LoadVolumeSettings
		return (1.0f, 1.0f, 1.0f); // Master, Music, Sfx
	}

	
	// Sauvegarder les paramètres
	public void SaveVolumeSettings()
	{
		var config = new ConfigFile();
		config.SetValue("audio", "master_volume", GetMasterVolume());
		config.SetValue("audio", "music_volume", GetMusicVolume());
		config.SetValue("audio", "sfx_volume", GetSfxVolume());
		config.Save("user://audio_settings.cfg");
	}
	
	// Charger les paramètres
	private void LoadVolumeSettings()
	{
		var config = new ConfigFile();
		Error err = config.Load("user://audio_settings.cfg");
		
		if (err == Error.Ok)
		{
			SetMasterVolume((float)config.GetValue("audio", "master_volume", 1.0f));
			SetMusicVolume((float)config.GetValue("audio", "music_volume", 1.0f));
			SetSfxVolume((float)config.GetValue("audio", "sfx_volume", 1.0f));
		}
		else
		{
			// Valeurs par défaut
			SetMasterVolume(1.0f);
			SetMusicVolume(0.8f);
			SetSfxVolume(1.0f);
		}
	}
}
