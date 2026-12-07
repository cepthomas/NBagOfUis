using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;

namespace Ephemera.NBagOfUis;

/// <summary>The standard ProgressBar ignores the ForeColor property - this is the fix.</summary>
public class ProgressBarEx : ProgressBar
{
    /// <summary>Drawing the active elements of a control.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get; set; } = Color.LightPink;

    /// <summary>Border width.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Border { get; set; } = 1;

    /// <summary>
    /// Build me one.
    /// </summary>
    public ProgressBarEx()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
    }

    /// <summary>
    /// Draw me one.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnPaint(PaintEventArgs e)
    {
        Rectangle rect = ClientRectangle;
        Graphics g = e.Graphics;
        g.Clear(BackColor);

        // Calculate the progress fill width
        if (Value > 0)
        {
            float pct = (float)(Value - Minimum) / (Maximum - Minimum);
            Rectangle fillRect = new(rect.X, rect.Y, (int)(rect.Width * pct), rect.Height);

            using var brush = new SolidBrush(DrawColor);
            g.FillRectangle(brush, fillRect);
        }

        // Draw custom border.
        if (Border > 0)
        {
            using var borderPen = new Pen(Color.Black, Border);
            g.DrawRectangle(borderPen, 0, 0, rect.Width - 1, rect.Height - 1);
        }
    }
}
