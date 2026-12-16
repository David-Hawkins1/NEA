using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using MonoGameLibrary;
using MonoGameLibrary.Graphics;
using MonoGameLibrary.Physics;
using MonoGameLibrary.Scenes;
using NEA.Controllers;

namespace NEA.Scenes;

public class GameScene : Scene
{
    private Tilemap _tilemap;
    private PhysicsWorld _physicsWorld;
    private PhysicsObject _player;
    private List<PhysicsObject> _platforms;
    private PlayerController _playerController;
    private FlowerController _flowerController;

    public override void LoadContent()
    {
        // Clear any leftover Gum UI elements from StartScene
        Gum.GumService.Default.Root.Children.Clear();

        _tilemap = Tilemap.FromTiledJson(
            Content,
            "Tiles/DungeonTileset",
            "Content/Maps/TestMap.tmj",
            scale: 3.0f
        );
    }

    public override void Initialize()
    {
        // Calls LoadContent() first so _tilemap is ready
        base.Initialize();

        _physicsWorld = new PhysicsWorld();
        _platforms = new List<PhysicsObject>();

        // Offset Y by half the player's height (16) because PhysicsObject uses center coordinates
        _player = new PhysicsObject(
            new Vector2(_tilemap.PlayerSpawn.X, _tilemap.PlayerSpawn.Y - 16),
            32,
            32
        );
        _playerController = new PlayerController(_player, Core.Input);
        float floorTopY = 1000f; // Replace with your floor's actual top Y coordinate
        Vector2 flowerStartPosition = new Vector2(_player.Position.X + 80f, floorTopY - 12);

        _flowerController = new FlowerController(
            _playerController,
            _player,
            flowerStartPosition
        );
        _physicsWorld.Add(_flowerController.Flower);
        _physicsWorld.Add(_player);

        // Pass rect.Center so each PhysicsObject's center-origin Bounds align with Tiled's rectangles
        foreach (Rectangle rect in _tilemap.Colliders)
        {
            AddPlatform(
                new Vector2(rect.Center.X, rect.Center.Y),
                rect.Width,
                rect.Height
            );
        }
    }

    private void AddPlatform(
        Vector2 position,
        float width,
        float height)
    {
        PhysicsObject platform =
            new PhysicsObject(position, width, height)
            {
                Rigidbody =
                {
                    IsKinematic = true
                }
            };

        _platforms.Add(platform);
        _physicsWorld.AddCollider(platform.Bounds);
    }

    public override void Update(GameTime gameTime)
    {
        if (Core.Input.Keyboard.WasKeyJustPressed(Keys.Escape))
        {
            Core.ChangeScene(new StartScene());
            return;
        }

        _playerController.Update(gameTime);
        _flowerController.Update(gameTime);
        _physicsWorld.Step(gameTime);

        base.Update(gameTime);
    }

    public override void Draw(GameTime gameTime)
    {
        Core.SpriteBatch.Begin(samplerState: SamplerState.PointClamp);

        _tilemap.Draw(Core.SpriteBatch);

        Core.SpriteBatch.Draw(
            Core.Pixel,
            _player.Bounds,
            Color.Red
        );
        
        _flowerController.Draw(Core.SpriteBatch, Core.Pixel);
        Core.SpriteBatch.End();

        base.Draw(gameTime);
    }

    public override void Dispose()
    {
        Gum.GumService.Default.Root.Children.Clear();

        base.Dispose();
    }
}
