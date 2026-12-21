public class SceneLoader
{
    public Scene LoadScene(string filePath)
    {
        var scene = new Scene();
        var lines = System.IO.File.ReadAllLines(filePath);
        SceneEntry entry = null;
        foreach (var line in lines)
        {
            if (line.StartsWith("Portrait:"))
            {
                if (entry != null)
                {
                    scene.AddEntry(entry);
                }
                entry = new SceneEntry();
                entry.Portrait = line.Substring("Portrait:".Length).Trim();
            }
            else if (line.StartsWith("Name:"))
            {
                entry.Name = line.Substring("Name:".Length).Trim();
            }
            else if (line.StartsWith("Dialogue:"))
            {
                entry.Dialogue = line.Substring("Dialogue:".Length).Trim().Trim('"');
            }
        }
        if (entry != null)
        {
            if (string.IsNullOrEmpty(entry.Portrait) || string.IsNullOrEmpty(entry.Name) || string.IsNullOrEmpty(entry.Dialogue))
            {
                throw new System.Exception("Incomplete scene entry found.");
            }

            scene.AddEntry(entry);
        }
        return scene;
    }
}