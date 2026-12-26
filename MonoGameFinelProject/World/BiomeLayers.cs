namespace MonoGameFinelProject;

public static class BiomeLayers
{
    public static void ApplyBiome1(LevelDefinition level)
    {
        level.ParallaxLayers.Clear();

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "TerrainSky",
            Y = 0f, Scale = 1f, Parallax = 0f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "TerrainHills",
            Y = 350f, Scale = 1f, Parallax = 0.2f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "TerrainBackgroundTrees",
            Y = 370f, Scale = 1f, Parallax = 0.3f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "TerrainGround",
            Y = 900f, Scale = 0.3f, Parallax = 1.5f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "TerrainForegroundFoliage",
            Y = 1010f, Scale = 0.2f, Parallax = 1.2f,
            BottomY = 1080f,
            Placement = ParallaxPlacement.Foreground
        });
    }
    
      public static void ApplyBiome2(LevelDefinition level)
    {
        level.ParallaxLayers.Clear();

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B2Sky",
            Y = 0f,
            Scale = 1f,
            Parallax = 0f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B2Mountains",
            Y = 250f,
            Scale = 1f,
            Parallax = 0.2f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B2Middle",
            Y = 500f,
            Scale = 1f,
            Parallax = 0.5f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B2Foreground1",
            Y = 0f,
            Scale = 1f,
            Parallax = 1.2f,
            BottomY = 1350f,
            Placement = ParallaxPlacement.Background
        });
    }

    public static void ApplyBiome3(LevelDefinition level)
    {
        level.ParallaxLayers.Clear();

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B3Sky",
            Y = 0f,
            Scale = 1f,
            Parallax = 0f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B3BackgroundMountains",
            Y = 200f,
            Scale = 1f,
            Parallax = 0.1f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B3Mountains",
            Y = 350f,
            Scale = 1f,
            Parallax = 0.25f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B3Middle",
            Y = 500f,
            Scale = 1f,
            Parallax = 0.5f,
            Placement = ParallaxPlacement.Background
        });

        level.ParallaxLayers.Add(new ParallaxDefinition
        {
            SpriteName = "B3Foreground1",
            Y = 0f,
            Scale = 1f,
            Parallax = 1.2f,
            BottomY = 1350f,
            Placement = ParallaxPlacement.Background
        });
    }
}