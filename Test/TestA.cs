using Ephemera.NBagOfTricks;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace Ephemera.NBagOfUis.Test
{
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
            btnYo2.Image = bmp;
            tsBtn.Image = bmp;

            // min -> max  0 -> 100
            pot1.ValueChanged += (_, __) => Tell($"pot1:{pot1.Value}");
            // -1 -> 1
            pan1.ValueChanged += (_, __) => vuLog.AddValue(pan1.Value * 50.0 + 50.0);


            // sl1 0 -> 100
            //            slider1.ValueChanged += (_, __) => meterLinear.AddValue(slider1.Value);
            // sl2 2 -> 19
            //            slider2.ValueChanged += (_, __) => meterDots.AddValue(slider2.Value);
            //
            //            toolStripSlider1.ValueChanged += (_, __) => Tell($"toolStripSlider1:{toolStripSlider1.Value}");
            //
            //            pan1.ValueChanged += (_, __) => toolStripMeter1.AddValue(pan1.Value * 50.0 + 50.0);

            // private VuMeter vuLog;
            // private VuMeter vuLinear;
            // private VolumeControl volH;
            // private VolumeControl volV;

            // private Slider slider2;
            // private Button btnYo2;

            // private ToolStripButton tsBtn;
            // private ToolStripVolumeControl tsVolCtl;
            // private ToolStripVuMeter tsVum;


            ///// Go-go-go.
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
}
