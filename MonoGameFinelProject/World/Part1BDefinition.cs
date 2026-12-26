namespace MonoGameFinelProject;

public static class Part1BDefinition
{
    public static LevelDefinition Create()
    {
        LevelDefinition level = FirstLevelDefinition.Create();

        level.Id = "1B";
        level.DisplayName = "Biome 1 - Part B";
        level.PlayerLocalX = 120f;

        level.Sections.RemoveRange(0, 3);

        for (int i = 0; i < level.Sections.Count; i++)
            level.Sections[i].Index = i;

        BiomeLayers.ApplyBiome1(level);

        return level;
    }
}