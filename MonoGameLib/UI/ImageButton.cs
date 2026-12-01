using Gum.Forms.Controls;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace MonoGameLibrary.UI;

public class ImageButton
{
    private readonly Texture2D _normalTexture;
    private readonly Texture2D _hoverTexture;
    private readonly Rectangle _visualBounds;
    private readonly Rectangle _hitboxBounds;
    private float _hoverAlpha;

    public Button GumButton { get; }

    public ImageButton(
        Button gumButton,
        Texture2D normalTexture,
        Texture2D hoverTexture,
        Rectangle visualBounds,
        Rectangle hitboxBounds)
    {
        GumButton = gumButton;
        _normalTexture = normalTexture;
        _hoverTexture = hoverTexture;
        _visualBounds = visualBounds;
        _hitboxBounds = hitboxBounds;
    }

    public bool Contains(Point mousePosition)
    {
        return _hitboxBounds.Contains(mousePosition);
    }

    public void Draw(SpriteBatch spriteBatch, bool hovered)
    {
        float target = hovered ? 1f : 0f;
        _hoverAlpha = MathHelper.Lerp(_hoverAlpha, target, 0.25f);

        float scaleBoost = 1f + (0.04f * _hoverAlpha);

        float baseScale = MathHelper.Min(
            (float)_visualBounds.Width / _hoverTexture.Width,
            (float)_visualBounds.Height / _hoverTexture.Height
        );

        float finalScale = baseScale * scaleBoost;
        int width = (int)(_hoverTexture.Width * finalScale);
        int height = (int)(_hoverTexture.Height * finalScale);

        Rectangle destination = new Rectangle(
            _visualBounds.Center.X - width / 2,
            _visualBounds.Center.Y - height / 2,
            width,
            height
        );

        // Normal text drops to 0% opacity by the time _hoverAlpha reaches 0.25 (very fast)
        float normalAlpha = MathHelper.Clamp(1f - (_hoverAlpha * 4f), 0f, 1f);

        if (normalAlpha > 0.01f)
        {
            spriteBatch.Draw(
                _normalTexture,
                destination,
                Color.White * normalAlpha
            );
        }

        if (_hoverAlpha > 0.01f)
        {
            spriteBatch.Draw(
                _hoverTexture,
                destination,
                Color.White * _hoverAlpha
            );
        }
    }
}