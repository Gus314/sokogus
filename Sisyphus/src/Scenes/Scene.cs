public class Scene
{
    public List<SceneEntry> Entries { get; set; }

    public Scene()
    {
        Entries = new List<SceneEntry>();
    }

    public void AddEntry(SceneEntry entry)
    {
        Entries.Add(entry);
    }
}