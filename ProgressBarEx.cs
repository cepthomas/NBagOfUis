using System.Drawing;
using System.Windows.Forms;
using System.ComponentModel;
using System.Windows.Forms.Design;
using System.Reflection;

namespace Ephemera.NBagOfUis;

/// <summary>The standard ProgressBar ignores the ForeColor and Border properties - this is the fix.</summary>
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


/// <summary>Toolstrip container for ProgressBarEx.</summary>
[ToolStripItemDesignerAvailability(ToolStripItemDesignerAvailability.ToolStrip | ToolStripItemDesignerAvailability.StatusStrip)]
public class ToolStripProgressBarEx : ToolStripControlHost
{
    #region Fields
    /// <summary>Contained control.</summary>
    readonly ProgressBarEx _pbar;

    /// <summary>Last text.</summary>
    string _toolTipText = "";
    #endregion

    #region Properties added for this control
    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Color DrawColor { get { return _pbar.DrawColor; } set { _pbar.DrawColor = value; } }

    /// <summary>For styling.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Border { get { return _pbar.Border; } set { _pbar.Border = value; } }
    #endregion

    #region Properties mapped to contained control
    /// <summary>Flavor.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public ProgressBarStyle Style { get { return _pbar.Style; } set { _pbar.Style = value; } }

    /// <summary>Flavor.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int MarqueeAnimationSpeed { get { return _pbar.MarqueeAnimationSpeed; } set { _pbar.MarqueeAnimationSpeed = value; } }

    /// <summary>Maximum Value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Maximum { get { return _pbar.Maximum; } set { _pbar.Maximum = value; } }

    /// <summary>Minimum Value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Minimum { get { return _pbar.Minimum; } set { _pbar.Minimum = value; } }

    /// <summary>Per step resolution of this slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Step { get { return _pbar.Step; } set { _pbar.Step = value; } }

    /// <summary>The current value of the slider.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int Value { get { return _pbar.Value; } set { _pbar.Value = value; } }

    /// <summary>Optional border.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public new Padding Padding { get { return _pbar.Padding; } set { _pbar.Padding = value; } }

    /// <summary>This how to do tooltips for progress. Clunky but works.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string ToolTipTextEx
    {
        get
        {
            return _toolTipText;
        }
        set
        {
            // Only update if the text actually changed.
            if (_toolTipText != value)
            {
                if (Owner == null) return;
                _toolTipText = value;

                // Get the internal ToolTip via reflection.
                PropertyInfo? prop = typeof(ToolStrip).GetProperty("ToolTip", BindingFlags.NonPublic | BindingFlags.Instance);
                if (prop is not null && prop.GetValue(Owner) is ToolTip toolTip)
                {
                    // Re-trigger the tooltip at the current cursor position.
                    var cursorPos = Owner.PointToClient(Cursor.Position);
                    toolTip.Show(_toolTipText, Owner, cursorPos.X, cursorPos.Y + 20);
                }
            }
        }
    }
    #endregion

    /// <summary>Make one.</summary>
    public ToolStripProgressBarEx() : base(new ProgressBarEx())
    {
        _pbar = (ProgressBarEx)Control;
        AutoSize = false;
        Width = _pbar.Width;
    }

    /// <summary>Pass through.</summary>
    /// <returns></returns>
    public override string ToString()
    {
        return _pbar.ToString();
    }

    /// <summary>Pass through.</summary>
    public void Increment(int value)
    {
        _pbar.Increment(value);
    }

    /// <summary>Pass through.</summary>
    public void PerformStep()
    {
        _pbar.PerformStep();
    }
}
