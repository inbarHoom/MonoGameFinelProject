using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameFinelProject.Screens;

public class MapScreen : IGameScreen
{
    private readonly CampaignProgress _campaignProgress;
    private readonly SpriteFont _font;
    
    private readonly LevelPartId[] _parts =
    {
        LevelPartId.Part1A,
        LevelPartId.Part1B,
        LevelPartId.Part2A,
        LevelPartId.Part2B,
        LevelPartId.Part3A,
        LevelPartId.Part3B
    };
    
    private readonly Vector2[] _partPositions =
    {
        new(0.05f, 0.40f),
        new(0.27f, 0.83f),
        new(0.30f, 0.45f),
        new(0.35f, 0.10f),
        new(0.60f, 0.85f),
        new(0.85f, 0.70f)
    };
    
    public MapScreen(CampaignProgress campaignProgress, SpriteFont font)
    {
        _campaignProgress = campaignProgress;
        _font = font;
    }
    
    public void Enter() { }

    public void Update(GameTime gameTime) { }

    public void Draw(SpriteBatch spriteBatch)
    {
        Texture2D pixel = SpriteManager.GetSprite("Pixel").texture;

        spriteBatch.Draw(
            pixel,
            new Rectangle(0, 0, (int)Game1.ScreenSize.X, (int)Game1.ScreenSize.Y),
            Color.Black * 0.5f);

        // MapAppear10 is the fully opened scroll frame.
        Texture2D scroll = SpriteManager.GetSprite("MapAppear10").texture;

        float maxWidth = Game1.ScreenSize.X * 0.96f;
        float maxHeight = Game1.ScreenSize.Y * 0.96f;
        float scale = Math.Min(maxWidth / scroll.Width, maxHeight / scroll.Height);

        int width = (int)(scroll.Width * scale);
        int height = (int)(scroll.Height * scale);

        Rectangle scrollBounds = new Rectangle(
            ((int)Game1.ScreenSize.X - width) / 2,
            ((int)Game1.ScreenSize.Y - height) / 2,
            width,
            height);

        spriteBatch.Draw(scroll, scrollBounds, Color.White);
        
        Texture2D landscape = SpriteManager.GetSprite("MapLandScape").texture;
        Texture2D routes = SpriteManager.GetSprite("MapRoutes").texture;

        Rectangle mapArea = new Rectangle(
            scrollBounds.X + (int)(scrollBounds.Width * 0.22f),
            scrollBounds.Y + (int)(scrollBounds.Height * 0.30f),
            (int)(scrollBounds.Width * 0.56f),
            (int)(scrollBounds.Height * 0.50f));

        float artScale = Math.Min(mapArea.Width / (float)landscape.Width, mapArea.Height / (float)landscape.Height);

        int landscapeWidth = (int)(landscape.Width * artScale);
        int landscapeHeight = (int)(landscape.Height * artScale);

        Rectangle landscapeBounds = new Rectangle(
            mapArea.Center.X - landscapeWidth / 2,
            mapArea.Center.Y - landscapeHeight / 2,
            landscapeWidth,
            landscapeHeight);

        spriteBatch.Draw(landscape, landscapeBounds, Color.White);

        float routeScale = artScale * 1.15f;
        
        int routeWidth = (int)(routes.Width * routeScale);
        int routeHeight = (int)(routes.Height * routeScale);

        Rectangle routeBounds = new Rectangle(
            landscapeBounds.Center.X - routeWidth / 2 + 30,
            landscapeBounds.Center.Y - routeHeight / 2 -15,
            routeWidth,
            routeHeight);

        spriteBatch.Draw(routes, routeBounds, Color.White);
        
        for (int i = 0; i < _parts.Length; i++)
        {
            Vector2 position = new Vector2(
                routeBounds.X + routeBounds.Width * _partPositions[i].X,
                routeBounds.Y + routeBounds.Height * _partPositions[i].Y);

            string label = _parts[i].ToString();
            Color color = _campaignProgress.IsUnlocked(_parts[i])
                ? Color.Yellow
                : Color.DimGray;

            Vector2 labelScale = new Vector2(1.5f);
            
            spriteBatch.DrawString(_font, label, position + new Vector2(1f, 1f),
                Color.Black, 0f, Vector2.Zero, labelScale, SpriteEffects.None,0f);

            spriteBatch.DrawString(_font, label, position, color,
                0f, Vector2.Zero, labelScale, SpriteEffects.None,0f);
        }
    }

    public void Exit() { }
}