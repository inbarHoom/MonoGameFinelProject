using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;

namespace MonoGameFinelProject;

public static class PlayerHUD
{
    public static void Create(Player player, SpriteFont font)
    {
        const float uiScale = 3.5f;
        const int uiX = 15;
        const int uiY = 15;

        SceneManager.Add(new PlayerHealthBar(
            player, new Vector2(uiX, uiY), uiScale));

        var staminaBackground = new Sprite("BackgroundBar");
        staminaBackground._sourceRectangle = new Rectangle(31, 8, 71, 3);
        staminaBackground._transform._position =
            new Vector2(uiX + 31 * uiScale, uiY + 18 * uiScale);
        staminaBackground._transform._scale = new Vector2(uiScale);
        AddHudSprite(staminaBackground);

        AddHudSprite(new PlayerStaminaBar(
            player, new Vector2(uiX, uiY), uiScale));

        var barUI = new Sprite("BarUI");
        barUI._transform._position = new Vector2(uiX, uiY);
        barUI._transform._scale = new Vector2(uiScale);
        AddHudSprite(barUI);

        var coinIcon = new Sprite("Money");
        coinIcon._transform._position = new Vector2(
            uiX + 31 * uiScale,
            uiY + 32 * uiScale - 10);
        coinIcon._transform._scale = new Vector2(1.2f);
        AddHudSprite(coinIcon);

        var coinCount = new Text();
        coinCount._transform._position = new Vector2(
            coinIcon._transform._position.X * 1.5f,
            coinIcon._transform._position.Y + 30);

        coinCount._font = font;
        coinCount._textScale = new Vector2(2.5f);
        coinCount._text = "0";

        SceneManager.Add(coinCount);

        player.WalletChanged += balance =>
            coinCount._text = balance.ToString();

        player.NotifyWalletChanged();
        
          const float itemSlotScale = 3f;
       const float iconScale = 0.3f;
       const int bottomMargin = 24;
       const int leftMargin = 60;

       float slotWidth = 32 * itemSlotScale;   
       float slotHeight = 32 * itemSlotScale;
       float iconSize = 256 * iconScale;       
        float slotSize = 32 * itemSlotScale;
        const float attackSlotGap = 20f;
        const float rightMargin = 80f;

        float slotY = Game1.ScreenSize.Y - slotSize - bottomMargin;
        float leftSlotX = leftMargin; 
        float rightSlotX = leftSlotX + slotSize + attackSlotGap; 
        float pickupSlotX = rightSlotX + slotSize + attackSlotGap; 
        
        float inventorySlotX = Game1.ScreenSize.X - slotSize - rightMargin;
        
       var leftSlot = new Sprite("ItemSlot");
       leftSlot._transform._position = new Vector2(leftSlotX, slotY);
       leftSlot._transform._scale = new Vector2(itemSlotScale);
       AddHudSprite(leftSlot);
       
       var rightSlot = new Sprite("ItemSlot");
       rightSlot._transform._position = new Vector2(rightSlotX, slotY);
       rightSlot._transform._scale = new Vector2(itemSlotScale);
       AddHudSprite(rightSlot);
       
       var pickupSlot = new Sprite("ItemSlot");
       pickupSlot._transform._position = new Vector2(pickupSlotX, slotY);
       pickupSlot._transform._scale = new Vector2(itemSlotScale);
       AddHudSprite(pickupSlot);
       
       var inventorySlot = new Sprite("ItemSlot");
       inventorySlot._transform._position = new Vector2(inventorySlotX, slotY);
       inventorySlot._transform._scale = new Vector2(itemSlotScale);
       AddHudSprite(inventorySlot);
       
       SceneManager.Add(new InventorySlotUI(player, new Vector2(inventorySlotX, slotY), slotSize, font));
       var lightIcon = new Sprite("LightAttackUI");
       lightIcon._transform._position= new Vector2(leftSlotX + (slotWidth - iconSize) / 2, slotY + (slotHeight - iconSize) / 2);
       lightIcon._transform._scale = new Vector2(iconScale);
       AddHudSprite(lightIcon);
       
       var heavyIcon = new Sprite("HeavyAttackUI");
       heavyIcon._transform._position = new Vector2(rightSlotX + (slotWidth - iconSize) / 2, slotY + (slotHeight - iconSize) / 2);
       heavyIcon._transform._scale = new Vector2(iconScale);
       AddHudSprite(heavyIcon);
       
       float pickupIconScale = iconSize / 32f;
       var pickupIcon = new Sprite("PickupIcon");
       pickupIcon._transform._position = new Vector2(pickupSlotX + (slotWidth - iconSize) / 2, slotY + (slotHeight - iconSize) / 2);
       pickupIcon._transform._scale = new Vector2(pickupIconScale);
       AddHudSprite(pickupIcon);
       
       Vector2 lightIconPosition = new Vector2(
           leftSlotX + (slotWidth - iconSize) / 2, 
           slotY + (slotHeight - iconSize) / 2);
       
       Vector2 heavyIconPosition = new Vector2(
           rightSlotX + (slotWidth - iconSize) / 2,
           slotY + (slotHeight - iconSize) / 2);
       
       float keyScale = 4f;
       
       Vector2 keyOffset = new Vector2(-30, -30);
       
       Vector2 pickupSlotPosition = new Vector2(pickupSlotX + (slotWidth - iconSize) / 2,
           slotY + (slotHeight - iconSize) / 2);
       
       Vector2 inventorySlotPosition = new Vector2( inventorySlotX + (slotWidth - iconSize) / 2,
           slotY + (slotHeight - iconSize) / 2);
       
       Vector2  lightKeyPosition = new Vector2(
           (int)MathF.Round(lightIconPosition.X + keyOffset.X),
           (int)MathF.Round(lightIconPosition.Y + keyOffset.Y));
       
       Vector2  heavyKeyPosition = new Vector2(
           (int)MathF.Round(heavyIconPosition.X + keyOffset.X),
           (int)MathF.Round(heavyIconPosition.Y + keyOffset.Y));
       
       var lightKeyPrompt = new KeyboardPrompt(
           Keys.J,
           new Rectangle(0, 144, 16, 16), // J released
           new Rectangle(16, 144, 16, 16), // J held
           lightKeyPosition,
           keyScale);
       AddHudSprite(lightKeyPrompt);
       
       var heavyPrompt  = new KeyboardPrompt(
           Keys.K,
           new Rectangle(0, 160, 16, 16), // K released
           new Rectangle(16, 160, 16, 16), // K held
           heavyKeyPosition,
           keyScale);
       AddHudSprite(heavyPrompt);
       
       var pickupPrompt =new KeyboardPrompt(
           Keys.E,
           new Rectangle(0, 64, 16, 16), // E released
           new Rectangle(16, 64, 16, 16), // E held
           pickupSlotPosition + keyOffset,
           keyScale);
       AddHudSprite(pickupPrompt);
       
       var interactPrompt =new KeyboardPrompt(
           Keys.F,
           new Rectangle(0, 80, 16, 16), // F released
           new Rectangle(16, 80, 16, 16), // F held
           inventorySlotPosition + keyOffset,
           keyScale);
       AddHudSprite(interactPrompt);
       
      var invLeft =new KeyboardPrompt( 1,
           Keys.OemComma,
           new Rectangle(0, 270, 16, 16), // < released
           new Rectangle(16, 270, 16, 16),  // < pressed
           new Vector2(inventorySlot._transform._position.X + keyOffset.X - 25,inventorySlot._transform._position.Y + keyOffset.Y + 50 )
           ,keyScale); 
      AddHudSprite(invLeft);
      
       var invRight = new KeyboardPrompt( 1,
           Keys.OemPeriod,
           new Rectangle(0, 254, 16, 16), // < released
           new Rectangle(16, 254, 16, 16),  // < pressed
           new Vector2(inventorySlot._transform._position.X - keyOffset.X + 60,inventorySlot._transform._position.Y + keyOffset.Y + 50 )
           ,keyScale); 
       AddHudSprite(invRight);
    }

    private static void AddHudSprite(Sprite sprite)
    {
        sprite.UseCamera = false;
        SceneManager.Add(sprite);
    }
}