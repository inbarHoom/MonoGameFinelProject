using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using MonoGameFinelProject.Screens;
using System.Collections.Generic;

namespace MonoGameFinelProject;

public sealed class LobbyScreen : IGameScreen
{
    private readonly ScreenManager _screenManager;
    private LevelDefinition _lobbyDefinition;
    private readonly int _lobbyNumber;
    private LevelManager _levelManager;
    private Player _player;
    private readonly PlayerInventory _inventory;
    private KingNpc _king;
    private readonly SpriteFont _font;
    private readonly CampaignProgress _campaignProgress;
    private readonly System.Action<LevelPartId> _onStartPart;

    public LobbyScreen(ScreenManager screenManager,SpriteFont font, CampaignProgress campaignProgress, System.Action<LevelPartId> onStartPart,PlayerInventory inventory ,int lobbyNumber = 1)
    {
        _screenManager = screenManager;
        _font = font;
        _campaignProgress = campaignProgress;
        _onStartPart = onStartPart;
        _lobbyNumber = lobbyNumber;
        _inventory = inventory;
    }
    
    public void Enter()
    {
        _lobbyDefinition = LobbyCatalog.Create(_lobbyNumber);

        SceneManager.Clear();

        foreach (ParallaxDefinition layer in _lobbyDefinition.ParallaxLayers)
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

        var floor = new Sprite("Pixel");
        floor._transform._position = new Vector2(0, _lobbyDefinition.GroundY);

        floor._transform._scale = new Vector2(_lobbyDefinition.WorldWidth, 20);

        floor._color = Color.Transparent;
        SceneManager.Add(floor);

        var floorCollider = new Collider
        {
            Parent = floor,
            colliderType = Collider.e_ColliderType.Ground
        };
        SceneManager.Add(floorCollider);

        _player = new Player(_inventory);
        SceneManager.Add(_player);
        _player.CreateCollider();
        _player._transform._position = new Vector2(_lobbyDefinition.PlayerLocalX, 500);
        _king = new KingNpc(_player, new Vector2(_lobbyDefinition.GoodKingLocalX + 50, _lobbyDefinition.GroundY + 60));
        SceneManager.AddBefore(_king, _player);
        
        _levelManager = new LevelManager();
        _levelManager.AddSection(new LevelSection(0, _lobbyDefinition.WorldWidth));
        
            var section = new LevelSection(
                0, _lobbyDefinition.WorldWidth);

            var generator = new CampsiteGenerator();

            var weaponsSite = generator.GenerateMerchantCampsite(
                    section, _lobbyDefinition.GroundY, 750f)
                with { Stock = MerchantStock.Weapons };

            var potionsSite = generator.GenerateMerchantCampsite(
                    section, _lobbyDefinition.GroundY, 1550f)
                with { Stock = MerchantStock.Potions };

            var sites = new List<MerchantSiteInfo>
            {
                weaponsSite,
                potionsSite
            };

            var shops = new MerchantShopSystem(_player, _font, sites);

            _player.MerchantShop = shops;
            SceneManager.Add(shops);
            
            foreach (ParallaxDefinition layer in _lobbyDefinition.ParallaxLayers)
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
            
        var kingMenu = new KingInteractionMenu(_king, _player, _font, _lobbyDefinition.WorldWidth);
        _player.KingMenu = kingMenu;
        SceneManager.Add(kingMenu);
        
        kingMenu.OptionSelected += HandleKingMenuOption;
        
        PlayerHUD.Create(_player, _font);
    }

    public void Update(GameTime gameTime)
    {
        SceneManager.Instance.Update(gameTime);

        _levelManager.Update(_player);

        Camera2D.Follow(_player, _lobbyDefinition.WorldWidth, Game1.ScreenSize.X);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        SceneManager.Instance.Draw(spriteBatch);
    }

    public void Exit()
    {
        SceneManager.Clear();
    }
    
    private void HandleKingMenuOption(int selectedIndex)
    {
        if (selectedIndex != 0)
            return;

        var map = new MapScreen(_campaignProgress, _font);
        map.PartConfirmed += _onStartPart;

        _screenManager.PushOverlay(map);
    }
}