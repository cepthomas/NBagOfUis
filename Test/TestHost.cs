using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Diagnostics;
using System.Drawing.Design;
using System.Text.Json.Serialization;
using System.Reflection;
using Ephemera.NBagOfTricks;
using Ephemera.NBagOfUis;


namespace Ephemera.NBagOfUis.Test
{
    public partial class TestHost : Form
    {
        readonly TestSettings _settings = new();

        public TestHost()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.SupportsTransparentBackColor, true);
            InitializeComponent();

            // Must do this first before initializing.
            _settings = (TestSettings)SettingsCore.Load("Files", typeof(TestSettings), "test-settings.json");

            Location = new Point(_settings.FormGeometry.X, _settings.FormGeometry.Y);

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

            ///// Click grid.
            clickGrid1.AddStateType(0, Color.Blue, Color.AliceBlue);
            clickGrid1.AddStateType(1, Color.AliceBlue, Color.Blue);
            clickGrid1.AddStateType(2, Color.Red, Color.Salmon);
            string[] names = ["dignis", "cras", "tincidu", "loborti", "feugiat", "vivamus", "at", "augue", "eget"];
            for (int i = 0; i < names.Length; i++)
            {
                clickGrid1.AddIndicator(names[i], i);
            }
            clickGrid1.IndicatorChanged += ClickGrid_IndicatorChanged;
            clickGrid1.Show(4, 60, 20);

            ///// PropertyGridEx and UiType editor host.
            _settings.TestList.Clear();
            for (int i = 0; i < 5; i++)
            {
                _settings.TestList.Add($"ListItem{i}");
            }

            ///// Slider.
            slider1.Minimum = 0;
            slider1.Maximum = 100;
            slider1.Resolution = 5;
            slider1.Value = 40;
            slider1.Label = "|-|-|";
            slider1.ValueChanged += (_, __) => Tell($"Slider value: {slider1.Value}");

            ///// ProgressBars.
            // Ensure tooltips are enabled on the parent strip
            toolStrip1.ShowItemToolTips = true;

            //toolStripProgressBar1.DrawColor = Color.Yellow;
            toolStripProgressBar1.MouseMove += (sender, e) =>
            {
                var bar = (ToolStripProgressBar)sender!;
                string newText = $"mmove {e.Location.X}";
                // Only update if the text actually changed to prevent flickering
                if (bar.ToolTipText != newText)
                {
                    bar.ToolTipText = newText;
                }
            };

            toolStripProgressBarEx1.MouseMove += (sender, e) =>
            {
                toolStripProgressBarEx1.ToolTipTextEx = $"mmove {e.Location.X}";
            };

            /*
            toolStripProgressBarEx1.MouseMove += (object? sender, MouseEventArgs e) =>
            {
                var bar = (ToolStripProgressBarEx)sender!;
                string newText = $"mmove {e.Location.X}";
                // Only update if the text actually changed to prevent flickering
                if (bar.ToolTipText != newText)
                {
                    bar.ToolTipText = newText;
                    RefreshToolStripToolTip(bar.Owner, bar.Bounds, newText);
                }
            };

            void RefreshToolStripToolTip(ToolStrip parentStrip, Rectangle itemBounds, string text)
            {
                if (parentStrip == null) return;

                // Access the internal ToolTip of the ToolStrip/StatusStrip
                PropertyInfo prop = typeof(ToolStrip).GetProperty("ToolTip", BindingFlags.NonPublic | BindingFlags.Instance);
                if (prop?.GetValue(parentStrip) is ToolTip toolTip)
                {
                    // Re-trigger the tooltip at the current cursor position
                    var cursorPos = parentStrip.PointToClient(Cursor.Position);
                    toolTip.Show(text, parentStrip, cursorPos.X, cursorPos.Y + 20);
                }
            }
            */

            ///// Property grid.
            Image img = Image.FromFile(@"Files\glyphicons-22-snowflake.png");
            propGrid.SelectedObject = _settings;
            var lbl = propGrid.AddLabel("Blue", null, "The sky is blue");
            propGrid.AddButton("Red", null, "Blood is red", (_, __) => lbl!.Text = "->Red");
            propGrid.AddButton("", img, "Image is red", (_, __) => lbl!.Text = "->IRed");
            //propGrid.MoveSplitter(100);
            //propGrid.ExpandAllGridItems();
            //propGrid.ExpandGroup("Cat1", false);
            //propGrid.ShowProperty("TestString", false);

            ///// FilTree.
            filTree.FilterExts = [".txt", ".ntr", ".md", ".xml", ".cs", ".py"];
            filTree.IgnoreDirs = [".vs", ".git", "bin", "obj", "lib"];
            filTree.RootDirs = [$"{MiscUtils.GetSourcePath()}\\.."];
            filTree.RecentFiles = [$"{MiscUtils.GetSourcePath()}\\..\\LICENSE"];
            filTree.SplitterPosition = 40;
            filTree.SingleClickSelect = false;
            filTree.InitTree();
            filTree.FileSelected += (sender, fn) => { Tell($"Selected file: {fn}"); _settings.UpdateMru(fn); };

            ///// OptionsEditor and ChoiceSelector
            optionsEd.AllowEdit = true;
            optionsEd.BackColor = Color.LightCoral;
            optionsEd.Options = new() { { "Apple", true }, { "Orange", false }, { "Peach", true }, { "Bird", false }, { "Cow", true } };
            optionsEd.OptionsChanged += (_, __) => Tell($"Options changed:{optionsEd.Options.Where(o => o.Value == true).Count()}");
            choicer.Text = "Test choice";
            choicer.SetOptions(["Apple", "Orange", "Peach", "Bird", "Cow"]);
            choicer.ChoiceChanged += (_, __) => Tell($"Choicer changed:{choicer.SelectedChoice}");

            btnDump.Click += (_, __) =>
            {
                Tell($"ChoiceSelector: {choicer.SelectedChoice}");
                Tell($"OptionsEditor:");
                optionsEd.Options.ForEach(v => Tell($"{v.Key} is {v.Value}"));
            };

            ///// Drop down
            List<string> options =
            [
                "Open...",
                "Reload",
                "", // separator
                "Die Die"
            ];
            dropDownButton1.SetOptions(options);
            //dropDownButton1.Opening += (sender, evt) => dropDownButton1.SetOptions(options);
            dropDownButton1.Selected += (sender, sel) => { Tell($"Selected: {sel}"); };


            ///// Other stuff.
            btnSettings.Click += (_, __) => EditSettings();
            // pot1 0 -> 100
            pot1.ValueChanged += (_, __) => Tell($"pot1:{pot1.Value}");
            //pan -1 -> 1
            pan1.ValueChanged += (_, __) => meterLog.AddValue(pan1.Value * 50.0 + 50.0);
            // sl1 0 -> 100
            slider1.ValueChanged += (_, __) => meterLinear.AddValue(slider1.Value);
            // sl2 2 -> 19
            slider2.ValueChanged += (_, __) => meterDots.AddValue(slider2.Value);
            //
            toolStripSlider1.ValueChanged += (_, __) => Tell($"toolStripSlider1:{toolStripSlider1.Value}");
            //
            pan1.ValueChanged += (_, __) => toolStripMeter1.AddValue(pan1.Value * 50.0 + 50.0);

            /////// Graphics.
            string inputDir;
            string outputDir;

            var sdir = MiscUtils.GetSourcePath();
            inputDir = Path.Join(sdir, "files");
            outputDir = Path.Join(sdir, "out");

            /////// bmp => ico /////
            var bmp = (Bitmap)Image.FromFile(Path.Join(inputDir, "glyphicons-22-snowflake.png")); // 26x26
            // Save single icon.
            var ico = GraphicsUtils.CreateIcon(bmp, 32);
            GraphicsUtils.SaveIcon(ico, Path.Join(outputDir, "snowflake_32.ico")); // just 32.
            // Save icon family.
            ico = GraphicsUtils.CreateIcon(bmp);
            GraphicsUtils.SaveIcon(ico, Path.Join(outputDir, "snowflake_all.ico")); // all sizes

            ///// ico => bmp /////
            ico = GraphicsUtils.CreateIcon(Path.Join(inputDir, "crabe.ico"));
            var bmp2 = ico.ToBitmap();
            picGraphics.Image = bmp2;
            // Write it back.
            GraphicsUtils.SaveIcon(ico, Path.Join(outputDir, "copy_crabe.ico")); // all original resolutions.

            ///// misc /////
            btnYo.Image = bmp;
            btnYo.Click += (_, _) => GraphicsUtils.ColorizeControl(btnYo, Color.Orange);

            btnYo2.Image = bmp;
            btnYo2.Click += (_, _) => GraphicsUtils.ColorizeControl(btnYo2, Color.Orange);

            ///// Go-go-go.
            timer1.Interval = 100;
            timer1.Tick += (_, _) =>
            {
                toolStripProgressBarEx1.Value = toolStripProgressBarEx1.Value % toolStripProgressBarEx1.Maximum + 1;
                toolStripProgressBar1.Value = toolStripProgressBar1.Value % toolStripProgressBar1.Maximum + 1;
            };
            timer1.Enabled = true;
        }

        protected override void OnLoad(EventArgs e)
        {
            propGrid.ResizeDescriptionArea(6); // This doesn't work in constructor.

            base.OnLoad(e);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            SaveSettings();
            base.OnFormClosing(e);
        }

        void EditSettings()
        {
            // Edit them.
            bool restart = false;
            var changes = SettingsEditor.Edit(_settings, "Edit me!!!", 400);

            foreach (var (name, cat) in changes)
            {
                switch (name)
                {
                    case "DrawColor":
                    case "FileLogLevel":
                    case "NotifLogLevel":
                        restart = true;
                        break;

                        //case "SingleClickSelect":
                        //    filTree.SingleClickSelect = _settings.SingleClickSelect;
                        //    break;

                        //case "SplitterPosition":
                        //    filTree.SplitterPosition = _settings.SplitterPosition;
                        //    break;
                }
            }

            if (restart)
            {
                MessageBox.Show("Restart required for device changes to take effect");
            }

            _settings.FormGeometry = new Rectangle(Location.X, Location.Y, Size.Width, Size.Height);
            _settings.Save();

            // Update
            //filTree.Init();
        }

        void ClickGrid_IndicatorChanged(object? sender, IndicatorEventArgs e)
        {
            int state = ++e.State % 3;
            clickGrid1.SetIndicator(e.Id, state);
            tvInfo.Append($"ClickGrid:{e.Id}->{state}");
        }

        void Tell(string msg)
        {
            tvInfo.Append(msg);
        }

        void SaveSettings()
        {
            _settings.FormGeometry = new Rectangle(Location.X, Location.Y, Width, Height);
            _settings.Save();
        }
    }

    public class TestSettings : SettingsCore
    {
        [DisplayName("Test List")]
        [Description("Describe Test List.")]
        [Category("Cat1")]
        [Browsable(true)]
        [Editor(typeof(StringListEditor), typeof(UITypeEditor))]
        public List<string> TestList { get; set; } = [];

        [DisplayName("Plain Font")]
        [Description("Describe Plain Font.")]
        [Category("Cat1")]
        [Browsable(true)]
        [JsonConverter(typeof(JsonFontConverter))]
        [Editor(typeof(FontEditor), typeof(UITypeEditor))]
        public Font? PlainFont { get; set; }

        [DisplayName("Monospace Font")]
        [Description("Describe Monospace Font.")]
        [Category("Cat1")]
        [Browsable(true)]
        [JsonConverter(typeof(JsonFontConverter))]
        [Editor(typeof(MonospaceFontEditor), typeof(UITypeEditor))]
        public Font? MonospaceFont { get; set; }

        [DisplayName("Test Color")]
        [Description("Describe Test Color.")]
        [Category("Cat2")]
        [Browsable(true)]
        [JsonConverter(typeof(JsonColorConverter))]
        [Editor(typeof(ColorEditor), typeof(UITypeEditor))]
        public Color? TestColor { get; set; } = Color.Salmon;

        [DisplayName("Test String")]
        [Description("Describe Test String.")]
        [Category("Cat2")]
        [Browsable(true)]
        public string TestString { get; set; } = "Just a test";

        [DisplayName("Single Click Select")]
        [Description("Generate event with single or double click.")]
        [Browsable(true)]
        public bool SingleClickSelect { get; set; } = false;

        [DisplayName("Splitter Position")]
        [Description("As percentage.")]
        [Browsable(true)]
        public int SplitterPosition { get; set; } = 30;

        [DisplayName("Sub Settings")]
        [Description("Sorting?")]
        [Category("Cat3")]
        [Browsable(true)]
        public List<SubSettings> SubSettings { get; set; } = [];
    }

    public class SubSettings
    {
        [DisplayName("AAA")]
        [Description("AAA")]
        [Category("CatX")]
        [Browsable(true)]
        public int AAA { get; set; } = 1;

        [DisplayName("CCC")]
        [Description("CCC")]
        [Category("CatX")]
        [Browsable(true)]
        public int CCC { get; set; } = 1;

        [DisplayName("BBB")]
        [Description("BBB")]
        [Category("CatX")]
        [Browsable(true)]
        public int BBB { get; set; } = 1;
    }
}
