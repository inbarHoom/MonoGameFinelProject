namespace MonoGameFinelProject;

public static class LevelCatalog
{
    public static LevelDefinition Create(LevelPartId part)
    {
        return part switch
        {
            LevelPartId.Part1A => Part1ADefinition.Create(),
            LevelPartId.Part1B => Part1BDefinition.Create(),
            LevelPartId.Part2A => Part2ADefinition.Create(),

            _ => throw new System.NotImplementedException(
                $"Level {part} has not been created yet.")
        };
    }
}