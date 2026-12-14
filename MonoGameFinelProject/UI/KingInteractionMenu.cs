using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameFinelProject;

public sealed class KingInteractionMenu : IUpdatable , IDrawable
{
    private readonly KingNpc _king;
    private readonly Player _player;
    private readonly SpriteFont _font;
    private readonly float _worldWidth;
    private Vector2 _menuPosition;
    private KeyboardState _previousKeyboardState;
    private int _previousScrollWheelValue;
    
    public bool IsVisible => _isVisible;

    public event Action<int> OptionSelected;
    
    private readonly string[] _options =
    {
        "Open map",
        "Spawn dummy",
        "Lore"
    };

    private const float InteractionRange = 220f;
   // private const float MenuWidth = 180f;
    private const float Gap = 8f;

    private int _selectedIndex;
    private bool _isVisible;

    public KingInteractionMenu(KingNpc king, Player player, SpriteFont font, float worldWidth)
    {
        _king = king;
        _player = player;
        _font = font;
        _worldWidth = worldWidth;
        _previousKeyboardState = Keyboard.GetState();
        _previousScrollWheelValue = Mouse.GetState().ScrollWheelValue;
    }

    public void Update(GameTime gameTime)
    {
        KeyboardState keyboard = Keyboard.GetState();
        MouseState mouse = Mouse.GetState();

        bool upPressed =
            keyboard.IsKeyDown(Keys.Up) &&
            _previousKeyboardState.IsKeyUp(Keys.Up);

        bool downPressed =
            keyboard.IsKeyDown(Keys.Down) &&
            _previousKeyboardState.IsKeyUp(Keys.Down);

        int scrollChange =
            mouse.ScrollWheelValue - _previousScrollWheelValue;

        _previousKeyboardState = keyboard;
        _previousScrollWheelValue = mouse.ScrollWheelValue;
        
        float kingWidth =
            _king._sourceRectangle.Width * _king._transform._scale.X;

        float playerWidth =
            _player._sourceRectangle.Width * _player._transform._scale.X;

        float kingLeft = _king._transform._position.X;
        float kingRight = kingLeft + kingWidth;
        float kingCenterX = kingLeft + kingWidth / 2f;

        float playerCenterX =
            _player._transform._position.X + playerWidth / 2f;

        _isVisible = Math.Abs(playerCenterX - kingCenterX) <= InteractionRange;

        if (!_isVisible)
            return;
        
        if (upPressed)
            MoveSelection(-1);
        else if (downPressed)
            MoveSelection(1);
        else if (scrollChange != 0)
            MoveSelection(scrollChange > 0 ? -1 : 1);

        float menuX = playerCenterX < kingCenterX
            ? kingRight + Gap
            : kingLeft - GetMenuWidth() - Gap;

        menuX = MathHelper.Clamp(
            menuX,
            0f,
            Math.Max(0f, _worldWidth - GetMenuWidth()));

        _menuPosition = new Vector2(menuX, _king._transform._position.Y + 40f);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (!_isVisible)
            return;

        float zoom = Camera2D.Zoom;
        float rowSpacing = _font.LineSpacing + 4f;

        for (int i = 0; i < _options.Length; i++)
        {
            Vector2 worldPosition = _menuPosition + new Vector2(0f, i * rowSpacing);

            Vector2 screenPosition = new Vector2(
                (worldPosition.X - Camera2D.Position.X) * zoom,
                Game1.ScreenSize.Y / 2f
                + (worldPosition.Y - Game1.ScreenSize.Y / 2f) * zoom
                - 200f);

            Vector2 textScale = new Vector2(zoom);
            Color textColor = i == _selectedIndex
                ? Color.Yellow
                : Color.White;

            for (int x = -1; x <= 1; x++)
            {
                for (int y = -1; y <= 1; y++)
                {
                    if (x == 0 && y == 0)
                        continue;

                    spriteBatch.DrawString(
                        _font,
                        _options[i],
                        screenPosition + new Vector2(x, y),
                        Color.Black,
                        0f,
                        Vector2.Zero,
                        textScale,
                        SpriteEffects.None,
                        0f);
                }
            }
            spriteBatch.DrawString(
                _font,
                _options[i],
                screenPosition,
                textColor,
                0f,
                Vector2.Zero,
                textScale,
                SpriteEffects.None,
                0f);
        }
    }
    private float GetMenuWidth()
    {
        float width = 0f;

        foreach (string option in _options)
            width = Math.Max(width, _font.MeasureString(option).X);

        return width + 4f; // small allowance for the outline
    }
    private void MoveSelection(int direction)
    {
        _selectedIndex =
            (_selectedIndex + direction + _options.Length) % _options.Length;
    }
    
    public void ConfirmSelection()
    {
        if (_isVisible)
            OptionSelected?.Invoke(_selectedIndex);
    }
}