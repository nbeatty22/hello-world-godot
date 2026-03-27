using Godot;

public partial class SfxPlayer : Node
{
	private float _sampleRate = 22050f;

	public void PlayPickup()
	{
		PlaySound(new[] { 440f, 660f, 880f }, 0.06f, 0.25f);
	}

	public void PlayShoot()
	{
		PlaySound(new[] { 800f, 400f, 200f }, 0.04f, 0.3f);
	}

	public void PlayKill()
	{
		PlaySound(new[] { 200f, 300f, 400f, 600f, 800f }, 0.05f, 0.3f);
	}

	private void PlaySound(float[] freqs, float noteDuration, float volume)
	{
		var generator = new AudioStreamGenerator();
		generator.MixRate = _sampleRate;
		generator.BufferLength = freqs.Length * noteDuration + 0.05f;

		var player = new AudioStreamPlayer();
		player.Stream = generator;
		player.VolumeDb = -8f;
		AddChild(player);
		player.Play();

		var playback = player.GetStreamPlayback() as AudioStreamGeneratorPlayback;
		if (playback == null)
			return;

		int samplesPerNote = (int)(_sampleRate * noteDuration);
		float phase = 0f;

		foreach (float freq in freqs)
		{
			for (int i = 0; i < samplesPerNote; i++)
			{
				float t = (float)i / samplesPerNote;
				float envelope = 1f - t;
				float sample = (phase < 0.5f ? 1f : -1f) * volume * envelope;
				playback.PushFrame(new Vector2(sample, sample));
				phase += freq / _sampleRate;
				if (phase > 1f) phase -= 1f;
			}
		}

		player.Finished += () => player.QueueFree();
	}
}
