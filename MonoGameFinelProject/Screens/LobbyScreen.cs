using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameFinelProject;

public sealed class LobbyScreen : IGameScreen
{
    private LevelDefinition _lobbyDefinition;
    private LevelManager _levelManager;
    private Player _player;
    private KingNpc _king;
    private readonly SpriteFont _font;

    public LobbyScreen(SpriteFont font)
    {
        _font = font;
    }
    
    public void Enter()
    {
         _lobbyDefinition = LobbyLevelDefinition.Create();

        SceneManager.Clear();

        foreach (ParallaxDefinition layer in _lobbyDefinition.ParallaxLayers)
        {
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

        _player = SceneManager.Create<Player>();
        _player.CreateCollider();
        _player._transform._position = new Vector2(_lobbyDefinition.PlayerLocalX, 500);
        _king = new KingNpc(_player, new Vector2(_lobbyDefinition.GoodKingLocalX + 50, _lobbyDefinition.GroundY + 60));
        SceneManager.AddBefore(_king, _player);
        
        SceneManager.Add(new KingInteractionMenu(_king, _player, _font, _lobbyDefinition.WorldWidth));
        
        _levelManager = new LevelManager();
        _levelManager.AddSection(new LevelSection(0, _lobbyDefinition.WorldWidth));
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
    
}