using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;


namespace MonoGameFinelProject.Screens;

public class MapScreen : IGameScreen
{
    private readonly CampaignProgress _campaignProgress;
    private readonly SpriteFont _font;
    private int _selectedIndex;
    private KeyboardState _previousKeyboardState;

    public event Action<LevelPartId> PartConfirmed;
    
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

    public void Enter()
    {
        _selectedIndex = 0;
        _previousKeyboardState = Keyboard.GetState();
    }

    public void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();

        bool leftPressed =
            (keyboard.IsKeyDown(Keys.Left) &&
             _previousKeyboardState.IsKeyUp(Keys.Left)) ||
            (keyboard.IsKeyDown(Keys.OemComma) &&
             _previousKeyboardState.IsKeyUp(Keys.OemComma));

        bool rightPressed =
            (keyboard.IsKeyDown(Keys.Right) &&
             _previousKeyboardState.IsKeyUp(Keys.Right)) ||
            (keyboard.IsKeyDown(Keys.OemPeriod) &&
             _previousKeyboardState.IsKeyUp(Keys.OemPeriod));

        bool confirmPressed =
            keyboard.IsKeyDown(Keys.E) &&
            _previousKeyboardState.IsKeyUp(Keys.E);

        if (leftPressed)
            MoveSelection(-1);
        else if (rightPressed)
            MoveSelection(1);

        _previousKeyboardState = keyboard;

        if (confirmPressed)
        {
            LevelPartId selectedPart = _parts[_selectedIndex];

            if (_campaignProgress.IsUnlocked(selectedPart))
                PartConfirmed?.Invoke(selectedPart);
        }
    }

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
        
        Texture2D house = SpriteManager.GetSprite("MapHouse").texture;
        
        for (int i = 0; i < _parts.Length; i++)
        {
            Vector2 position = new Vector2(
                routeBounds.X + routeBounds.Width * _partPositions[i].X,
                routeBounds.Y + routeBounds.Height * _partPositions[i].Y);

            string label = _parts[i].ToString();
            bool unlocked = _campaignProgress.IsUnlocked(_parts[i]);

            Vector2 labelScale = new Vector2(1.5f);
            Vector2 labelSize = _font.MeasureString(label) * labelScale;

            Vector2 center = position + labelSize / 2f;

            float iconScale = 5f;
            int iconWidth = (int)(house.Width * iconScale);
            int iconHeight = (int)(house.Height * iconScale);

            Rectangle houseBounds = new Rectangle(
                (int)(center.X - iconWidth / 2f),
                (int)(center.Y - iconHeight / 2f),
                iconWidth,
                iconHeight);

            Color houseColor = unlocked ? Color.LightGreen : Color.Gray;
            Color labelColor = unlocked ? Color.LightGreen : Color.Gray;


            if (i == _selectedIndex)
            {
                houseColor = Color.Gold;
                labelColor = Color.Gold;
            }

            spriteBatch.Draw(house, houseBounds, houseColor);
            
            Vector2 labelPosition = new Vector2(
                center.X - labelSize.X / 2f,
                houseBounds.Top - labelSize.Y + 20f);

            
            spriteBatch.DrawString(
                _font, label, labelPosition + Vector2.One, Color.Black,
                0f, Vector2.Zero, labelScale, SpriteEffects.None, 0f);

            spriteBatch.DrawString(
                _font, label, labelPosition, labelColor,
                0f, Vector2.Zero, labelScale, SpriteEffects.None, 0f);
        }
    }
    
    private void MoveSelection(int direction)
    {
        _selectedIndex = (_selectedIndex + direction + _parts.Length) % _parts.Length;
    }

    public void Exit() { }
}