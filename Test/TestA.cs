using Ephemera.NBagOfTricks;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Ephemera.NBagOfUis.Test;

public partial class TestA : Form
{
    public TestA()
    {
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
        InitializeComponent();

        var sdir = MiscUtils.GetSourcePath();
        var inputDir = Path.Join(sdir, "files");
        var outputDir = Path.Join(sdir, "out");

        // Text viewer.
        tvInfo.BackColor = Color.Wheat;
        tvInfo.Prompt = ">";

        // Init controls.
        var bmp = (Bitmap)Image.FromFile(Path.Join(inputDir, "glyphicons-22-snowflake.png")); // 26x26
        btnYo.Image = bmp;
        tsBtn.Image = bmp;

        // -1 -> 1
        pan1.ValueChanged += (_, __) => met1.AddValue(pan1.Value * 50.0 + 50.0);


        // sl1 0 -> 100
        //            slider1.ValueChanged += (_, __) => meterLinear.AddValue(slider1.Value);
        // sl2 2 -> 19
        //            slider2.ValueChanged += (_, __) => meterDots.AddValue(slider2.Value);
        //
        //            toolStripSlider1.ValueChanged += (_, __) => Tell($"toolStripSlider1:{toolStripSlider1.Value}");
        //
        //            pan1.ValueChanged += (_, __) => toolStripMeter1.AddValue(pan1.Value * 50.0 + 50.0);

        //private VolumeMeter met1;
        //private VolumeMeter met2;
        //private VolumeControl vol1;
        //private VolumeControl vol2;
        //private Pan pan1;
        //private ToolStripVolumeControl tsvol1;
        //private ToolStripVuMeter tsmet1;


        ///// Go-go-go. 0.1 second is a good update period for metering.
        timer1.Interval = 100;
        timer1.Tick += (_, _) =>
        {
            //toolStripProgressBarEx1.Value = toolStripProgressBarEx1.Value % toolStripProgressBarEx1.Maximum + 1;
            //toolStripProgressBar1.Value = toolStripProgressBar1.Value % toolStripProgressBar1.Maximum + 1;
        };
        timer1.Enabled = true;

    }

    /// <summary>
    /// Hey!!
    /// </summary>
    /// <param name="msg"></param>
    void Tell(string msg)
    {
        tvInfo.Append(msg);
    }
}
