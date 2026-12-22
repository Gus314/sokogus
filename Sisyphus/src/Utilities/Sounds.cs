using Microsoft.Xna.Framework.Audio;

public static class Sounds
{
    private const int SampleRate = 44100;
    private static DynamicSoundEffectInstance? sound;

    public static void Initialize()
    {
        sound ??= new DynamicSoundEffectInstance(SampleRate, AudioChannels.Mono);
    }

    public static void Play(List<(int frequency, int duration)> notes)
    {
        // Board logic can also run without an audio device, such as in tests.
        if (sound == null)
            return;

        var sampleCount = notes.Sum(note => (int)(SampleRate * note.duration / 1000.0));
        var buffer = new byte[sampleCount * 2];
        var offset = 0;

        foreach (var (frequency, duration) in notes)
        {
            var noteSamples = (int)(SampleRate * duration / 1000.0);
            for (int i = 0; i < noteSamples; i++)
            {
                var envelope = Math.Min(1.0, Math.Min(i, noteSamples - i - 1) / (SampleRate * 0.005));
                var sample = (short)(Math.Sin(2 * Math.PI * frequency * i / SampleRate) * envelope * 3000);
                buffer[offset++] = (byte)(sample & 0xff);
                buffer[offset++] = (byte)(sample >> 8);
            }
        }

        sound.SubmitBuffer(buffer);
        if (sound.State == SoundState.Stopped)
            sound.Play();
    }

    public static void Shutdown()
    {
        sound?.Dispose();
        sound = null;
    }
}
