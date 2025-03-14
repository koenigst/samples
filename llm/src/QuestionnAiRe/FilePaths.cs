namespace QuestionnAiRe;

[Obsolete]
public static class FilePaths
{
    public static string GetModel(string modelName)
    {
        return Path.GetFullPath(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "llm/models",
            modelName));
    }
}
