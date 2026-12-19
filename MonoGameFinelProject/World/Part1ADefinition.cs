namespace MonoGameFinelProject;

public static class Part1ADefinition
{
    public static LevelDefinition Create()
    {
        LevelDefinition level = FirstLevelDefinition.Create();

        level.Id = "1A";
        level.DisplayName = "Biome 1 - Part A";
        level.PlayerLocalX = 120f;
        
        level.Sections.RemoveRange(3, level.Sections.Count - 3);
        
        return level;
    }
}