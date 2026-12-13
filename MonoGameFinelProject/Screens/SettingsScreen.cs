using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;


namespace MonoGameFinelProject.Screens;

public sealed class SettingsScreen : IGameScreen
{
    private readonly SpriteFont _font;
     private readonly VolumeSlider _musicSlider;
    private readonly VolumeSlider _sfxSlider;
    private readonly MenuButton _backButton;
    private bool _waitForMouseRelease = true;

    public SettingsScreen(ScreenManager screenManager, SpriteFont font)
    {
        _font =  font;
        
        _musicSlider = new VolumeSlider(
            new Rectangle(800, 430, 320, 12),
            "Music",
            AudioManager.SongVolume,
            font,
            value => AudioManager.SongVolume = value);

        _sfxSlider = new VolumeSlider(
            new Rectangle(800, 530, 320, 12),
            "Sound Effects",
            AudioManager.SoundEffectVolume,
            font,
            value => AudioManager.SoundEffectVolume = value);

        _backButton = new MenuButton(
            new Rectangle(820, 650, 280, 80),
            "Back",
            font,
            () => screenManager.PopOverlay(),
            2f);
    }

    public void Enter() { }

    public void Update(GameTime gameTime)
    {
        if (_waitForMouseRelease)
        {
            if (Mouse.GetState().LeftButton == ButtonState.Released)
                _waitForMouseRelease = false;
            return;
        }

        _musicSlider.Update();
        _sfxSlider.Update();
        _backButton.Update();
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

        spriteBatch.Draw(
            borders.texture,
            new Rectangle(620, 180, 680, 720),
            borders[1, 3],
            Color.White);

        const float titleScale = 2f;
        Vector2 titleSize = _font.MeasureString("Settings") * titleScale;

        spriteBatch.DrawString(
            _font,
            "Settings",
            new Vector2(
                (Game1.ScreenSize.X - titleSize.X) / 2,
                270),
            Color.White,
            0f,
            Vector2.Zero,
            new Vector2(titleScale),
            SpriteEffects.None,
            0f);

        _musicSlider.Draw(spriteBatch);
        _sfxSlider.Draw(spriteBatch);
        _backButton.Draw(spriteBatch);
    }

    public void Exit() { }
}