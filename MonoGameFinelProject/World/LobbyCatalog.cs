namespace MonoGameFinelProject;

public static class LobbyCatalog
{
    public static LevelDefinition Create(int lobbyNumber)
    {
        return lobbyNumber switch
        {
            1 => CreateLobby(1, 1),
            2 => CreateLobby(2, 1),
            3 => CreateLobby(3, 2),
            4 => CreateLobby(4, 2),
            5 => CreateLobby(5, 3),
            6 => CreateLobby(6, 3),
            7 => CreateLobby(7, 1),

            _ => throw new System.ArgumentOutOfRangeException(
                nameof(lobbyNumber))
        };
    }

    private static LevelDefinition CreateLobby(
        int lobbyNumber, int biome)
    {
        LevelDefinition level = LobbyLevelDefinition.Create();

        level.Id = $"lobby-{lobbyNumber}";
        level.DisplayName = $"Lobby {lobbyNumber}";

        switch (biome)
        {
            case 1:
                BiomeLayers.ApplyBiome1(level);
                break;

            case 2:
                BiomeLayers.ApplyBiome2(level);
                break;

            case 3:
                BiomeLayers.ApplyBiome3(level);
                break;
        }

        return level;
    }
}