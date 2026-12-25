using System.Drawing.Drawing2D;
using TsDssConverter.Tray;

namespace TsDssConverter.Tests;

/// <summary>The "?" of the top bar (2.1.2, Daan: it did not sit exactly in the middle of its disc).</summary>
public class HelpButtonTests
{
    [Theory]
    [InlineData(20f)]  // 100%
    [InlineData(25f)]  // 125%
    [InlineData(30f)]  // 150%
    public void TheQuestionMark_SitsInTheMiddleOfItsDisc(float discSize)
    {
        using var button = new HelpButton { Font = Theme.CreateBodyFont() };
        var disc = new RectangleF(7.5f, 3.25f, discSize, discSize);

        using GraphicsPath sign = button.QuestionMark(disc);
        RectangleF outline = sign.GetBounds();

        Assert.InRange(outline.X + outline.Width / 2 - (disc.X + disc.Width / 2), -0.25f, 0.25f);
        Assert.InRange(outline.Y + outline.Height / 2 - (disc.Y + disc.Height / 2), -0.25f, 0.25f);
        Assert.InRange(outline.Height, discSize * HelpButton.QuestionMarkShare - 0.25f, discSize * HelpButton.QuestionMarkShare + 0.25f);
    }
}
