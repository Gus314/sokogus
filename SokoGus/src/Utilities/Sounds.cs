using System;
using System.Collections.Generic;
public class Sounds
{
    // Play console.beep using  a task run to avoid blocking the main thread.
    public static void Play(List<(int frequency, int duration)> notes)
    {
        System.Threading.Tasks.Task.Run(() =>
        {
            foreach (var note in notes)
            {
                Console.Beep(note.frequency, note.duration);
            }
        });
    }
}