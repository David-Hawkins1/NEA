using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.Graphics;

public class Tilemap
{
    private readonly Tileset _tileset;
    private readonly int[] _tiles;

    public int Rows { get; }
    public int Columns { get; }
    public int Count { get; }
    public Vector2 Scale { get; set; }
    public float TileWidth => _tileset.TileWidth * Scale.X;
    public float TileHeight => _tileset.TileHeight * Scale.Y;

    public List<Rectangle> Colliders { get; } = new();
    public Vector2 PlayerSpawn { get; private set; }

    public Tilemap(Tileset tileset, int columns, int rows)
    {
        _tileset = tileset;
        Rows = rows;
        Columns = columns;
        Count = Columns * Rows;
        Scale = Vector2.One;
        _tiles = new int[Count];
    }

    public void SetTile(int index, int tilesetID) => _tiles[index] = tilesetID;

    public void SetTile(int column, int row, int tilesetID) => SetTile(row * Columns + column, tilesetID);

    public void Draw(SpriteBatch spriteBatch)
    {
        for (int i = 0; i < Count; i++)
        {
            int tilesetID = _tiles[i];
            if (tilesetID == 0) continue; // 0 in Tiled means empty space

            // Tiled IDs start at 1, while Tileset._tiles starts at 0
            TextureRegion tile = _tileset.GetTile(tilesetID - 1);

            int x = i % Columns;
            int y = i / Columns;

            Vector2 position = new Vector2(x * TileWidth, y * TileHeight);
            tile.Draw(spriteBatch, position, Color.White, 0.0f, Vector2.Zero, Scale, SpriteEffects.None, 1.0f);
        }
    }

    public static Tilemap FromTiledJson(ContentManager content, string tilesetAssetPath, string jsonFilePath, float scale = 3.0f)
    {
        string json = File.ReadAllText(jsonFilePath);
        var mapData = JsonSerializer.Deserialize<TiledMapData>(json);

        Texture2D texture = content.Load<Texture2D>(tilesetAssetPath);
        TextureRegion fullRegion = new TextureRegion(texture, 0, 0, texture.Width, texture.Height);
        Tileset tileset = new Tileset(fullRegion, mapData.TileWidth, mapData.TileHeight);

        Tilemap tilemap = new Tilemap(tileset, mapData.Width, mapData.Height)
        {
            Scale = new Vector2(scale, scale)
        };

        foreach (var layer in mapData.Layers)
        {
            if (layer.Name == "Tiles" && layer.Data != null)
            {
                for (int i = 0; i < layer.Data.Length; i++)
                {
                    tilemap.SetTile(i, layer.Data[i]);
                }
            }
            else if (layer.Name == "Platform" && layer.Objects != null)
            {
                foreach (var obj in layer.Objects)
                {
                    tilemap.Colliders.Add(new Rectangle(
                        (int)(obj.X * scale),
                        (int)(obj.Y * scale),
                        (int)(obj.Width * scale),
                        (int)(obj.Height * scale)
                    ));
                }
            }
            else if (layer.Name == "Key" && layer.Objects != null)
            {
                foreach (var obj in layer.Objects)
                {
                    if (obj.Name == "Spawn")
                    {
                        tilemap.PlayerSpawn = new Vector2(obj.X * scale, obj.Y * scale);
                    }
                }
            }
        }

        return tilemap;
    }

    private class TiledMapData
    {
        [JsonPropertyName("width")] public int Width { get; set; }
        [JsonPropertyName("height")] public int Height { get; set; }
        [JsonPropertyName("tilewidth")] public int TileWidth { get; set; }
        [JsonPropertyName("tileheight")] public int TileHeight { get; set; }
        [JsonPropertyName("layers")] public List<TiledLayerData> Layers { get; set; }
    }

    private class TiledLayerData
    {
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("data")] public int[] Data { get; set; }
        [JsonPropertyName("objects")] public List<TiledObjectData> Objects { get; set; }
    }

    private class TiledObjectData
    {
        [JsonPropertyName("name")] public string Name { get; set; }
        [JsonPropertyName("x")] public float X { get; set; }
        [JsonPropertyName("y")] public float Y { get; set; }
        [JsonPropertyName("width")] public float Width { get; set; }
        [JsonPropertyName("height")] public float Height { get; set; }
    }
}

