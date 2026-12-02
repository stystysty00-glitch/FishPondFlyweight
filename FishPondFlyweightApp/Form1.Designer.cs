namespace FishPondFlyweightApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpControls;
        private System.Windows.Forms.Label lblPreset;
        private System.Windows.Forms.ComboBox cmbPresetSet;
        private System.Windows.Forms.Button btnLoadPreset;
        private System.Windows.Forms.Label lblSpecies;
        private System.Windows.Forms.ComboBox cmbSpecies;
        private System.Windows.Forms.Label lblCount;
        private System.Windows.Forms.NumericUpDown numBatchCount;
        private System.Windows.Forms.Button btnAddSpeciesBatch;
        private System.Windows.Forms.Button btnToggleAnimation;
        private System.Windows.Forms.Button btnClearPond;

        private System.Windows.Forms.GroupBox grpPondView;
        private System.Windows.Forms.PictureBox picPond;

        private System.Windows.Forms.GroupBox grpStats;
        private System.Windows.Forms.TextBox txtStats;

        private System.Windows.Forms.GroupBox grpLog;
        private System.Windows.Forms.TextBox txtLog;

        private System.Windows.Forms.Timer pondTimer;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.grpControls = new System.Windows.Forms.GroupBox();
            this.lblPreset = new System.Windows.Forms.Label();
            this.cmbPresetSet = new System.Windows.Forms.ComboBox();
            this.btnLoadPreset = new System.Windows.Forms.Button();
            this.lblSpecies = new System.Windows.Forms.Label();
            this.cmbSpecies = new System.Windows.Forms.ComboBox();
            this.lblCount = new System.Windows.Forms.Label();
            this.numBatchCount = new System.Windows.Forms.NumericUpDown();
            this.btnAddSpeciesBatch = new System.Windows.Forms.Button();
            this.btnToggleAnimation = new System.Windows.Forms.Button();
            this.btnClearPond = new System.Windows.Forms.Button();

            this.grpPondView = new System.Windows.Forms.GroupBox();
            this.picPond = new System.Windows.Forms.PictureBox();

            this.grpStats = new System.Windows.Forms.GroupBox();
            this.txtStats = new System.Windows.Forms.TextBox();

            this.grpLog = new System.Windows.Forms.GroupBox();
            this.txtLog = new System.Windows.Forms.TextBox();

            this.pondTimer = new System.Windows.Forms.Timer(this.components);

            this.grpControls.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBatchCount)).BeginInit();
            this.grpPondView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPond)).BeginInit();
            this.grpStats.SuspendLayout();
            this.grpLog.SuspendLayout();
            this.SuspendLayout();

            // grpControls
            this.grpControls.Controls.Add(this.btnClearPond);
            this.grpControls.Controls.Add(this.btnToggleAnimation);
            this.grpControls.Controls.Add(this.btnAddSpeciesBatch);
            this.grpControls.Controls.Add(this.numBatchCount);
            this.grpControls.Controls.Add(this.lblCount);
            this.grpControls.Controls.Add(this.cmbSpecies);
            this.grpControls.Controls.Add(this.lblSpecies);
            this.grpControls.Controls.Add(this.btnLoadPreset);
            this.grpControls.Controls.Add(this.cmbPresetSet);
            this.grpControls.Controls.Add(this.lblPreset);
            this.grpControls.Location = new System.Drawing.Point(12, 12);
            this.grpControls.Size = new System.Drawing.Size(300, 380);
            this.grpControls.TabIndex = 0;
            this.grpControls.TabStop = false;
            this.grpControls.Text = "Набори рибок та керування ставком";

            // lblPreset
            this.lblPreset.AutoSize = true;
            this.lblPreset.Location = new System.Drawing.Point(14, 26);
            this.lblPreset.Size = new System.Drawing.Size(172, 15);
            this.lblPreset.Text = "Готовий набір рибок у ставку:";

            // cmbPresetSet
            this.cmbPresetSet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPresetSet.FormattingEnabled = true;
            this.cmbPresetSet.Location = new System.Drawing.Point(14, 46);
            this.cmbPresetSet.Size = new System.Drawing.Size(272, 23);
            this.cmbPresetSet.TabIndex = 0;

            // btnLoadPreset
            this.btnLoadPreset.Location = new System.Drawing.Point(14, 76);
            this.btnLoadPreset.Size = new System.Drawing.Size(272, 32);
            this.btnLoadPreset.TabIndex = 1;
            this.btnLoadPreset.Text = "Заселити обраний набір рибок";
            this.btnLoadPreset.UseVisualStyleBackColor = true;
            this.btnLoadPreset.Click += new System.EventHandler(this.btnLoadPreset_Click);

            // lblSpecies
            this.lblSpecies.AutoSize = true;
            this.lblSpecies.Location = new System.Drawing.Point(14, 126);
            this.lblSpecies.Size = new System.Drawing.Size(186, 15);
            this.lblSpecies.Text = "Додати рибок конкретного виду:";

            // cmbSpecies
            this.cmbSpecies.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSpecies.FormattingEnabled = true;
            this.cmbSpecies.Location = new System.Drawing.Point(14, 146);
            this.cmbSpecies.Size = new System.Drawing.Size(272, 23);
            this.cmbSpecies.TabIndex = 2;

            // lblCount
            this.lblCount.AutoSize = true;
            this.lblCount.Location = new System.Drawing.Point(14, 184);
            this.lblCount.Size = new System.Drawing.Size(134, 15);
            this.lblCount.Text = "Кількість нових рибок:";

            // numBatchCount
            this.numBatchCount.Location = new System.Drawing.Point(166, 181);
            this.numBatchCount.Maximum = new decimal(new int[] { 500, 0, 0, 0 });
            this.numBatchCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numBatchCount.Size = new System.Drawing.Size(120, 23);
            this.numBatchCount.TabIndex = 3;
            this.numBatchCount.Value = new decimal(new int[] { 30, 0, 0, 0 });

            // btnAddSpeciesBatch
            this.btnAddSpeciesBatch.Location = new System.Drawing.Point(14, 214);
            this.btnAddSpeciesBatch.Size = new System.Drawing.Size(272, 34);
            this.btnAddSpeciesBatch.TabIndex = 4;
            this.btnAddSpeciesBatch.Text = "Додати рибок у ставок (через Flyweight)";
            this.btnAddSpeciesBatch.UseVisualStyleBackColor = true;
            this.btnAddSpeciesBatch.Click += new System.EventHandler(this.btnAddSpeciesBatch_Click);

            // btnToggleAnimation
            this.btnToggleAnimation.Location = new System.Drawing.Point(14, 276);
            this.btnToggleAnimation.Size = new System.Drawing.Size(272, 32);
            this.btnToggleAnimation.TabIndex = 5;
            this.btnToggleAnimation.Text = "Пауза руху рибок";
            this.btnToggleAnimation.UseVisualStyleBackColor = true;
            this.btnToggleAnimation.Click += new System.EventHandler(this.btnToggleAnimation_Click);

            // btnClearPond
            this.btnClearPond.Location = new System.Drawing.Point(14, 316);
            this.btnClearPond.Size = new System.Drawing.Size(272, 32);
            this.btnClearPond.TabIndex = 6;
            this.btnClearPond.Text = "Очистити ставок і пул фабрики";
            this.btnClearPond.UseVisualStyleBackColor = true;
            this.btnClearPond.Click += new System.EventHandler(this.btnClearPond_Click);

            // grpPondView
            this.grpPondView.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPondView.Controls.Add(this.picPond);
            this.grpPondView.Location = new System.Drawing.Point(320, 12);
            this.grpPondView.Size = new System.Drawing.Size(668, 380);
            this.grpPondView.TabIndex = 1;
            this.grpPondView.TabStop = false;
            this.grpPondView.Text = "Імітація ставка (кожна рибка PondFish посилається на спільний FishSpeciesFlyweight)";

            // picPond
            this.picPond.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.picPond.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picPond.Location = new System.Drawing.Point(14, 24);
            this.picPond.Size = new System.Drawing.Size(640, 342);
            this.picPond.TabIndex = 0;
            this.picPond.TabStop = false;
            this.picPond.Paint += new System.Windows.Forms.PaintEventHandler(this.picPond_Paint);

            // grpStats
            this.grpStats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)));
            this.grpStats.Controls.Add(this.txtStats);
            this.grpStats.Location = new System.Drawing.Point(12, 398);
            this.grpStats.Size = new System.Drawing.Size(475, 190);
            this.grpStats.TabIndex = 2;
            this.grpStats.TabStop = false;
            this.grpStats.Text = "Статистика FishFlyweightFactory та економія пам'яті";

            // txtStats
            this.txtStats.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtStats.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtStats.Location = new System.Drawing.Point(14, 22);
            this.txtStats.Multiline = true;
            this.txtStats.ReadOnly = true;
            this.txtStats.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtStats.Size = new System.Drawing.Size(447, 154);
            this.txtStats.TabIndex = 0;

            // grpLog
            this.grpLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.grpLog.Controls.Add(this.txtLog);
            this.grpLog.Location = new System.Drawing.Point(495, 398);
            this.grpLog.Size = new System.Drawing.Size(493, 190);
            this.grpLog.TabIndex = 3;
            this.grpLog.TabStop = false;
            this.grpLog.Text = "Журнал створення та повторного використання легковаговиків";

            // txtLog
            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                | System.Windows.Forms.AnchorStyles.Left)
                | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtLog.Location = new System.Drawing.Point(14, 22);
            this.txtLog.Multiline = true;
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(465, 154);
            this.txtLog.TabIndex = 0;

            // pondTimer
            this.pondTimer.Interval = 40;
            this.pondTimer.Tick += new System.EventHandler(this.pondTimer_Tick);

            // Form1
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1000, 600);
            this.Controls.Add(this.grpLog);
            this.Controls.Add(this.grpStats);
            this.Controls.Add(this.grpPondView);
            this.Controls.Add(this.grpControls);
            this.MinimumSize = new System.Drawing.Size(960, 600);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Імітація рибок у ставку — Патерн «Легковаговик» (Flyweight)";

            this.grpControls.ResumeLayout(false);
            this.grpControls.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numBatchCount)).EndInit();
            this.grpPondView.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPond)).EndInit();
            this.grpStats.ResumeLayout(false);
            this.grpStats.PerformLayout();
            this.grpLog.ResumeLayout(false);
            this.grpLog.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
