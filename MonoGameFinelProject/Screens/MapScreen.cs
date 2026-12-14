using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameFinelProject.Screens;

public class MapScreen : IGameScreen
{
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

        float maxWidth = Game1.ScreenSize.X * 0.9f;
        float maxHeight = Game1.ScreenSize.Y * 0.9f;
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

        int routeWidth = (int)(routes.Width * artScale);
        int routeHeight = (int)(routes.Height * artScale);

        Rectangle routeBounds = new Rectangle(
            landscapeBounds.Center.X - routeWidth / 2,
            landscapeBounds.Center.Y - routeHeight / 2,
            routeWidth,
            routeHeight);

        spriteBatch.Draw(routes, routeBounds, Color.White);
    }

    public void Exit() { }
}