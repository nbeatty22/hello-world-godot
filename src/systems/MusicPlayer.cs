using Godot;

public partial class MusicPlayer : AudioStreamPlayer
{
	private AudioStreamGeneratorPlayback _playback;
	private float _phase;
	private float _phase2;
	private float _sampleRate;
	private int _noteIndex;
	private int _samplesPlayed;
	private int _samplesPerNote;

	// Jaws-style alternating semitone pattern, low register
	private static readonly float[] Melody = {
		82.4f, 87.3f, 82.4f, 87.3f, 82.4f, 87.3f, 82.4f, 87.3f,  // E2-F2 creeping
		82.4f, 87.3f, 82.4f, 87.3f, 82.4f, 87.3f, 82.4f, 87.3f,  // repeat
		82.4f, 87.3f, 82.4f, 87.3f, 98f, 104f, 110f, 117f,        // builds up
		131f, 139f, 147f, 156f, 131f, 110f, 87.3f, 82.4f,          // climax and drop
	};

	// Durations per note in samples (alternating short-long for the lurching feel)
	private static readonly float[] NoteLengths = {
		0.4f, 0.4f, 0.35f, 0.35f, 0.3f, 0.3f, 0.25f, 0.25f,
		0.35f, 0.35f, 0.3f, 0.3f, 0.25f, 0.25f, 0.2f, 0.2f,
		0.2f, 0.2f, 0.2f, 0.2f, 0.15f, 0.15f, 0.15f, 0.15f,
		0.15f, 0.15f, 0.15f, 0.15f, 0.3f, 0.3f, 0.4f, 0.6f,
	};

	public override void _Ready()
	{
		var generator = new AudioStreamGenerator();
		generator.MixRate = 22050;
		generator.BufferLength = 0.5f;
		Stream = generator;
		_sampleRate = generator.MixRate;
		_samplesPerNote = (int)(_sampleRate * NoteLengths[0]);
		VolumeDb = -10f;
		Play();
		_playback = GetStreamPlayback() as AudioStreamGeneratorPlayback;
	}

	public override void _Process(double delta)
	{
		if (_playback == null)
			return;

		int framesAvailable = _playback.GetFramesAvailable();
		for (int i = 0; i < framesAvailable; i++)
		{
			float freq = Melody[_noteIndex];
			float noteProgress = (float)_samplesPlayed / _samplesPerNote;
			float envelope = 1f - noteProgress * 0.5f;

			// Deep square wave + sub-bass rumble
			float sample = SquareWave(_phase) * 0.3f * envelope
				+ SawWave(_phase2) * 0.15f * envelope;
			_playback.PushFrame(new Vector2(sample, sample));

			_phase += freq / _sampleRate;
			if (_phase > 1f) _phase -= 1f;

			// Sub oscillator one octave below
			_phase2 += (freq * 0.5f) / _sampleRate;
			if (_phase2 > 1f) _phase2 -= 1f;

			_samplesPlayed++;
			if (_samplesPlayed >= _samplesPerNote)
			{
				_samplesPlayed = 0;
				_noteIndex = (_noteIndex + 1) % Melody.Length;
				_samplesPerNote = (int)(_sampleRate * NoteLengths[_noteIndex]);
			}
		}
	}

	private static float SquareWave(float phase)
	{
		return phase < 0.5f ? 1f : -1f;
	}

	private static float SawWave(float phase)
	{
		return 2f * phase - 1f;
	}
}
