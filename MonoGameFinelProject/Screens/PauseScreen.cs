using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameFinelProject.Screens;

public sealed class PauseScreen : IGameScreen
{
    private readonly ScreenManager _screenManager;
    private readonly MenuButton _resumeButton;
    private readonly MenuButton _settingsButton;
    private readonly MenuButton _mainMenuButton;
    
    public PauseScreen(ScreenManager screenManager, SpriteFont font, Action onSettings, Action onMainMenu)
    {
        _screenManager = screenManager;

        const int buttonWidth = 280;
        const int buttonHeight = 80;
        const int gap = 20;

        int x = ((int)Game1.ScreenSize.X - buttonWidth) / 2;
        int firstY = ((int)Game1.ScreenSize.Y -
                      (buttonHeight * 3 + gap * 2)) / 2;

        _resumeButton = new MenuButton(
            new Rectangle(x, firstY, buttonWidth, buttonHeight),
            "Resume",
            font,
            () => _screenManager.PopOverlay(),
            2f);

        _settingsButton = new MenuButton(
            new Rectangle(x, firstY + buttonHeight + gap, buttonWidth, buttonHeight),
            "Settings",
            font,
            onSettings,
            2f);
        
        _mainMenuButton = new MenuButton(
            new Rectangle(x, firstY + (buttonHeight + gap) * 2, buttonWidth, buttonHeight),
            "Main Menu",
            font,
            onMainMenu,
            2f);
    }
    
    public void Enter()
    {
       
    }

    public void Update(GameTime gameTime)
    {
        _resumeButton.Update();
        _settingsButton.Update();
        _mainMenuButton.Update();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Texture2D pixel = SpriteManager.GetSprite("Pixel").texture;

        spriteBatch.Draw(
            pixel,
            new Rectangle(
                0,
                0,
                (int)Game1.ScreenSize.X,
                (int)Game1.ScreenSize.Y),
            Color.Black * 0.65f);
        
        Spritesheet borders = SpriteManager.GetSprite("BorderSheet");
        Rectangle panelBounds = new Rectangle(620, 180, 680, 720);

        spriteBatch.Draw(
            borders.texture,
            panelBounds,
            borders[1, 3],
            Color.White);
        
        _resumeButton.Draw(spriteBatch);
        _settingsButton.Draw(spriteBatch);
        _mainMenuButton.Draw(spriteBatch);
    }

    public void Exit()
    {
        
    }
}