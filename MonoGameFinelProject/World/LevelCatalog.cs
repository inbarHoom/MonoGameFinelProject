namespace MonoGameFinelProject;

public static class LevelCatalog
{
    public static LevelDefinition Create(LevelPartId part)
    {
        return part switch
        {
            LevelPartId.Part1A => Part1ADefinition.Create(),

            _ => throw new System.NotImplementedException(
                $"Level {part} has not been created yet.")
        };
    }
}