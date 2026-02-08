using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewValley;
using StardewValley.Menus;
using System.Diagnostics.CodeAnalysis;

namespace Core
{

    public class ModEntry : Mod
    {
        public struct Col
        {
            int red;
            int green;
            int blue;
             public Col(int r, int g, int b)
            {
                red = r;
                green = g;
                blue = b;
            }
             public Color ToColor()
            {
                return Color.FromNonPremultiplied(red, green, blue, 128);
            }
        }

        struct StoredTile
        {
            public Vector2 _postion;
            public Color _color;

            public StoredTile(Vector2 position, Color color)
            {
                _postion = position;
                _color = color;
            }

            public override int GetHashCode()
            {
                return (int)_postion.X*(int)_postion.Y;
            }
            public override bool Equals(object? obj)
            {
                if (obj is StoredTile other)
                {
                    return _postion == other._postion;
                }
                return false;
            }
        }

        public Col _color { get; set; } = new Col(255, 0, 0);

        HashSet<StoredTile> TileStorage = new HashSet<StoredTile>();

        Vector2 goal = new Vector2();

        public override void Entry(IModHelper helper)
        {
            helper.Events.Input.ButtonPressed += OnButtonPressed;
            helper.Events.Display.RenderedWorld += RenderedWorld;
        }

        private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
        {

            if (!Context.IsWorldReady)
                return;

            if (e.Button == SButton.U)
            {
                Game1.activeClickableMenu = new DialogueBox("Select tiles: Numpad 2 & Numpad 3^or mouse side buttons^Delete all selected tiles: numpad 0");
            }

            if (e.Button == SButton.NumPad5)
            { 
                goal = e.Cursor.Tile;
                WalkToPostion(
                    new Point((int)goal.X, (int)goal.Y)
                    );
            }

            if (e.Button == SButton.NumPad3 || e.Button == SButton.MouseX2)
            {
                AddTile(e.Cursor.Tile, _color);
            }

            if (e.Button == SButton.NumPad0)
            {
                TileStorage.Clear();
                Game1.hudMessages.Clear();
            }

        }

        private void RenderedWorld(object? sender, RenderedWorldEventArgs e)
        {
            SpriteBatch b = e.SpriteBatch;

            foreach (StoredTile tile in TileStorage)
            {
                var pos = Game1.GlobalToLocal(tile._postion * Game1.tileSize);
                b.Draw(Game1.staminaRect, new Rectangle((int)pos.X, (int)pos.Y, 64, 64), null, tile._color);
            }
        }


        //TODO: Add more color options(, maybe a way to customize colors via config file?)
        //TODO: make this work with multiple colors
        private void AddTile(Vector2 tile, Col color)
        {
            var newTile = new StoredTile(tile, color.ToColor());
            
            if (!TileStorage.Add(newTile))
            {
                // Tile already exists
                var existingTile = TileStorage.First(t => t.Equals(newTile));
                
                // If color is different, update it
                if (existingTile._color != newTile._color)
                {
                    TileStorage.Remove(newTile);
                    TileStorage.Add(newTile);
                }
                else
                {
                    // Same color, just remove it
                    TileStorage.Remove(newTile);
                }
            }

            Game1.hudMessages.Clear();
            Game1.addHUDMessage(new HUDMessage(message: $"Selected Tiles: {TileStorage.Count()}"));
        }

        private void WalkToPostion(Point p, Delegate? action = null)
        {
            Game1.player.controller = new StardewValley.Pathfinding.PathFindController(Game1.player, Game1.currentLocation, p, Game1.player.FacingDirection);
            for (int i = 0; i < 12; ++i)
            {
                Item item = Game1.player.Items.ElementAt(i);
                
                if (item == null) continue;

                if (item.Name == "Scythe")
                { 
                    Game1.player.CurrentToolIndex = i;
                    //Game1.player.CurrentTool.DoFunction(Game1.player.currentLocation, (int)Game1.player.position.X, (int)Game1.player.position.Y, 1, Game1.player);
                    //Game1.player.
                    //Game1.player.animateOnce(Game1.player.FacingDirection);
                    if (Game1.player.CurrentTool is Tool currentTool)
                    {
                        // 1. Start the usage (requires the location, X/Y coordinates, and the player)
                        //Game1.player.Halt();

                        // animateOnce(int index, float frameDuration, int numberOfFrames)
                        currentTool.beginUsing(Game1.currentLocation, (int)Game1.player.position.X, (int)Game1.player.position.Y, Game1.player);

                        // 2. Resolve the action
                        currentTool.endUsing(Game1.currentLocation, Game1.player);

                        // 3. Manually trigger the swinging animation so it looks right
                        Game1.player.animateOnce(Game1.player.FacingDirection);
                        Game1.player.resetState();
                    }
                }
            }


            action?.DynamicInvoke();
        }
    }
}

