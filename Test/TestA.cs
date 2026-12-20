using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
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



            ///// Text viewer.
            tvInfo.BackColor = Color.Wheat;
            tvInfo.Prompt = ">";
            tvInfo.Matchers =
            [
                new("50", FgColor: Color.Red),
                new("55", FgColor: Color.Green, BgColor: Color.AliceBlue),
                new("60", BgColor: Color.LightBlue),
                new("ClickGrid", BgColor: Color.LightGreen),
                //new("65", FgColor: Color.Green, WholeLine: false)
            ];


            pot1.ValueChanged += (_, __) => Tell($"pot1:{pot1.Value}");
            //pan -1 -> 1
            pan1.ValueChanged += (_, __) => vuLog.AddValue(pan1.Value * 50.0 + 50.0);
            // sl1 0 -> 100
//            slider1.ValueChanged += (_, __) => meterLinear.AddValue(slider1.Value);
            // sl2 2 -> 19
//            slider2.ValueChanged += (_, __) => meterDots.AddValue(slider2.Value);
            //
//            toolStripSlider1.ValueChanged += (_, __) => Tell($"toolStripSlider1:{toolStripSlider1.Value}");
            //
//            pan1.ValueChanged += (_, __) => toolStripMeter1.AddValue(pan1.Value * 50.0 + 50.0);


            ///// Go-go-go.
            timer1.Interval = 100;
            timer1.Tick += (_, _) =>
            {
                //toolStripProgressBarEx1.Value = toolStripProgressBarEx1.Value % toolStripProgressBarEx1.Maximum + 1;
                //toolStripProgressBar1.Value = toolStripProgressBar1.Value % toolStripProgressBar1.Maximum + 1;
            };
            timer1.Enabled = true;

        }

        void Tell(string msg)
        {
            tvInfo.Append(msg);
        }




    }
}
