namespace Ephemera.NBagOfUis.Test
{
    partial class TestA
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }


        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TestA));
            tvInfo = new TextViewer();
            timer1 = new System.Windows.Forms.Timer(components);
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            tsVolCtl = new ToolStripVolumeControl();
            toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            tsBtn = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            tsVum = new ToolStripVuMeter();
            toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            vuLog = new VolumeMeter();
            slider2 = new Slider();
            pan1 = new Pan();
            pot1 = new Pot();
            btnYo2 = new System.Windows.Forms.Button();
            toolTip1 = new System.Windows.Forms.ToolTip(components);
            vuLinear = new VolumeMeter();
            volH = new VolumeControl();
            volV = new VolumeControl();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tvInfo
            // 
            tvInfo.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tvInfo.Location = new System.Drawing.Point(13, 427);
            tvInfo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            tvInfo.MatchUseBackground = true;
            tvInfo.MaxText = 10000;
            tvInfo.Name = "tvInfo";
            tvInfo.Prompt = "";
            tvInfo.Size = new System.Drawing.Size(643, 206);
            tvInfo.TabIndex = 5;
            tvInfo.WordWrap = true;
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { tsVolCtl, toolStripSeparator4, tsBtn, toolStripSeparator1, tsVum, toolStripSeparator5 });
            toolStrip1.Location = new System.Drawing.Point(0, 0);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new System.Drawing.Size(670, 43);
            toolStrip1.TabIndex = 25;
            toolStrip1.Text = "toolStrip1";
            // 
            // tsVolCtl
            // 
            tsVolCtl.AccessibleName = "toolStripVolumeControl1";
            tsVolCtl.AutoSize = false;
            tsVolCtl.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tsVolCtl.DrawColor = System.Drawing.Color.White;
            tsVolCtl.Label = "tsvol";
            tsVolCtl.Maximum = 10D;
            tsVolCtl.Minimum = 0D;
            tsVolCtl.Name = "tsVolCtl";
            tsVolCtl.Resolution = 0.1D;
            tsVolCtl.Size = new System.Drawing.Size(150, 40);
            tsVolCtl.Text = "toolStripVolumeControl1";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new System.Drawing.Size(6, 43);
            // 
            // tsBtn
            // 
            tsBtn.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            tsBtn.Image = (System.Drawing.Image)resources.GetObject("tsBtn.Image");
            tsBtn.ImageTransparentColor = System.Drawing.Color.Magenta;
            tsBtn.Name = "tsBtn";
            tsBtn.Size = new System.Drawing.Size(29, 40);
            tsBtn.Text = "toolStripButton1";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(6, 43);
            // 
            // tsVum
            // 
            tsVum.AutoSize = false;
            tsVum.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tsVum.DrawColor = System.Drawing.Color.White;
            tsVum.Label = "tsvum";
            tsVum.Maximum = 100D;
            tsVum.MeterType = VuMeterType.Linear;
            tsVum.Minimum = 0D;
            tsVum.Name = "tsVum";
            tsVum.Size = new System.Drawing.Size(150, 40);
            tsVum.Text = "toolStripVuMeter1";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new System.Drawing.Size(6, 43);
            // 
            // vuLog
            // 
            vuLog.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            vuLog.DrawColor = System.Drawing.Color.OrangeRed;
            vuLog.Label = "log";
            vuLog.Location = new System.Drawing.Point(415, 106);
            vuLog.Maximum = 100D;
            vuLog.MeterType = VuMeterType.Log;
            vuLog.Minimum = 0D;
            vuLog.Name = "vuLog";
            vuLog.Orientation = System.Windows.Forms.Orientation.Vertical;
            vuLog.Size = new System.Drawing.Size(69, 193);
            vuLog.TabIndex = 27;
            // 
            // slider2
            // 
            slider2.BackColor = System.Drawing.Color.RosyBrown;
            slider2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            slider2.DrawColor = System.Drawing.Color.White;
            slider2.Label = "";
            slider2.Location = new System.Drawing.Point(330, 121);
            slider2.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            slider2.Maximum = 10D;
            slider2.Minimum = 0D;
            slider2.Name = "slider2";
            slider2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            slider2.Resolution = 0.1D;
            slider2.Size = new System.Drawing.Size(67, 163);
            slider2.TabIndex = 29;
            // 
            // pan1
            // 
            pan1.BackColor = System.Drawing.Color.LightSalmon;
            pan1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pan1.DrawColor = System.Drawing.Color.White;
            pan1.Location = new System.Drawing.Point(31, 347);
            pan1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            pan1.Name = "pan1";
            pan1.Size = new System.Drawing.Size(122, 46);
            pan1.TabIndex = 30;
            // 
            // pot1
            // 
            pot1.DrawColor = System.Drawing.Color.Black;
            pot1.Label = "???";
            pot1.Location = new System.Drawing.Point(14, 95);
            pot1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            pot1.Maximum = 100D;
            pot1.Minimum = 0D;
            pot1.Name = "pot1";
            pot1.Resolution = 5D;
            pot1.Size = new System.Drawing.Size(122, 107);
            pot1.TabIndex = 31;
            pot1.Taper = Taper.Linear;
            pot1.Value = 50D;
            // 
            // btnYo2
            // 
            btnYo2.Location = new System.Drawing.Point(537, 46);
            btnYo2.Name = "btnYo2";
            btnYo2.Size = new System.Drawing.Size(46, 46);
            btnYo2.TabIndex = 39;
            btnYo2.UseVisualStyleBackColor = true;
            // 
            // vuLinear
            // 
            vuLinear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            vuLinear.DrawColor = System.Drawing.Color.White;
            vuLinear.Label = "linHor";
            vuLinear.Location = new System.Drawing.Point(379, 332);
            vuLinear.Maximum = 100D;
            vuLinear.MeterType = VuMeterType.Linear;
            vuLinear.Minimum = 0D;
            vuLinear.Name = "vuLinear";
            vuLinear.Orientation = System.Windows.Forms.Orientation.Horizontal;
            vuLinear.Size = new System.Drawing.Size(188, 61);
            vuLinear.TabIndex = 40;
            // 
            // volH
            // 
            volH.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            volH.DrawColor = System.Drawing.Color.White;
            volH.Label = "volH";
            volH.Location = new System.Drawing.Point(167, 75);
            volH.Maximum = 10D;
            volH.Minimum = 0D;
            volH.Name = "volH";
            volH.Orientation = System.Windows.Forms.Orientation.Horizontal;
            volH.Resolution = 0.1D;
            volH.Size = new System.Drawing.Size(188, 38);
            volH.TabIndex = 41;
            // 
            // volV
            // 
            volV.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            volV.DrawColor = System.Drawing.Color.White;
            volV.Label = "volV";
            volV.Location = new System.Drawing.Point(208, 150);
            volV.Maximum = 10D;
            volV.Minimum = 0D;
            volV.Name = "volV";
            volV.Orientation = System.Windows.Forms.Orientation.Vertical;
            volV.Resolution = 0.1D;
            volV.Size = new System.Drawing.Size(45, 149);
            volV.TabIndex = 42;
            // 
            // TestA
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(670, 639);
            Controls.Add(volV);
            Controls.Add(volH);
            Controls.Add(vuLinear);
            Controls.Add(btnYo2);
            Controls.Add(pot1);
            Controls.Add(pan1);
            Controls.Add(slider2);
            Controls.Add(vuLog);
            Controls.Add(toolStrip1);
            Controls.Add(tvInfo);
            Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            Name = "TestA";
            Text = "TestHost";
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private TextViewer tvInfo;
        private VolumeMeter vuLog;
        private Slider slider2;
        private Pan pan1;
        private Pot pot1;
        private VolumeMeter vuLinear;
        private System.Windows.Forms.Button btnYo2;
        private VolumeControl volH;
        private VolumeControl volV;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton tsBtn;
        private ToolStripVolumeControl tsVolCtl;
        private ToolStripVuMeter tsVum;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.ToolTip toolTip1;
    }
}