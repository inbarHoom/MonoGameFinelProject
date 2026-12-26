using Microsoft.Xna.Framework.Graphics;
using MonoGameFinelProject;
using Microsoft.Xna.Framework;
using System;


namespace MonoGameFinelProject;

public class GameplayScreen : IGameScreen
{
    
    private readonly LevelPartId _part;
    private LevelDefinition _levelDefinition;

    private LevelManager _levelManager;
    private Player _player;
    private readonly PlayerInventory _inventory;
    private MerchantShopSystem _merchantShop;
    private readonly SpriteFont _font;
   
    private bool _hasFinished;
    private readonly Action<LevelPartId> _onLevelComplete;

    public GameplayScreen(LevelPartId part, SpriteFont font, Action<LevelPartId> onLevelComplete, PlayerInventory inventory)
    {
        _part = part;
        _font = font;
        _onLevelComplete = onLevelComplete;
        _inventory =  inventory;
    }

    
    public void Enter()
    {
        _levelDefinition = LevelCatalog.Create(_part);
        
        SceneManager.Clear();

        // Background scenery
        foreach (ParallaxDefinition layer in _levelDefinition.ParallaxLayers)
        {
            if (layer.Placement != ParallaxPlacement.Background)
                continue;

            SceneManager.Add(new ParallaxLayer(
                layer.SpriteName,
                layer.Y,
                layer.Scale,
                layer.Parallax,
                layer.BottomY));
        }

        // Ground
        var floor = new Sprite("Pixel");
        floor._transform._position =
            new Vector2(0, _levelDefinition.GroundY);

        floor._transform._scale =
            new Vector2(_levelDefinition.WorldWidth, 20);

        floor._color = Color.Transparent;
        SceneManager.Add(floor);

        SceneManager.Add(new Collider
        {
            Parent = floor,
            colliderType = Collider.e_ColliderType.Ground
        });

   
        // Build enemies, chests, campsites and sections
        var builder = new LevelBuilder();

        _levelManager = builder.Build(
            _levelDefinition,
            out var merchantSites);

        // Player
        _player = new Player(_inventory);
        SceneManager.Add(_player);
        _player.CreateCollider();

        _player._transform._position = new Vector2(
            _levelDefinition.PlayerLocalX,
            500f);
        
        
        // Merchants
        _merchantShop = new MerchantShopSystem(
            _player,
            _font,
            merchantSites);

        _player.MerchantShop = _merchantShop;
        SceneManager.Add(_merchantShop);

        // Foreground scenery
        foreach (ParallaxDefinition layer in _levelDefinition.ParallaxLayers)
        {
            if (layer.Placement != ParallaxPlacement.Foreground)
                continue;

            SceneManager.Add(new ParallaxLayer(
                layer.SpriteName,
                layer.Y,
                layer.Scale,
                layer.Parallax,
                layer.BottomY));
        }
        
        PlayerHUD.Create(_player, _font);
    }

    public void Update(GameTime gameTime) 
    {
        SceneManager.Instance.Update(gameTime);

        _levelManager.Update(_player);
        
        LevelSection current = _levelManager.CurrentSection;

        bool inFinalSection =
            current != null &&
            current.Right >= _levelDefinition.WorldWidth;

        bool finalSectionCleared =
            inFinalSection && current.IsCleared();

        bool reachedExit =
            _player._transform._position.X >=
            _levelDefinition.WorldWidth - 400f;

        if (!_hasFinished && finalSectionCleared && reachedExit)
        {
            _hasFinished = true;
            _onLevelComplete?.Invoke(_part);
            return;
        }

        Camera2D.Follow(
            _player,
            _levelDefinition.WorldWidth,
            Game1.ScreenSize.X); 
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        SceneManager.Instance.Draw(spriteBatch);
    }


    public void Exit()
    {
        SceneManager.Clear();
    }
}