using System;
using System.Collections.Generic;
using System.Windows.Forms;
using FishPondFlyweightLib;

namespace FishPondFlyweightApp
{
    public partial class Form1 : Form
    {
        private readonly PondSimulation simulation = new PondSimulation();

        public Form1()
        {
            InitializeComponent();
            DoubleBuffered = true;

            cmbSpecies.Items.AddRange(FishFlyweightFactory.AvailableSpecies);
            cmbSpecies.SelectedIndex = 0;

            cmbPresetSet.Items.AddRange(new object[]
            {
                "Набір 1: Мирний ставок (Карась + Короп — 60 рибок)",
                "Набір 2: Хижі риби (Щука + Окунь + Сом — 60 рибок)",
                "Набір 3: Повна екосистема (усі 5 видів — 150 рибок)"
            });
            cmbPresetSet.SelectedIndex = 2;

            ApplySelectedPreset();
            pondTimer.Start();
        }

        private void ApplySelectedPreset()
        {
            List<string> logs = simulation.LoadPresetSet(
                cmbPresetSet.SelectedIndex,
                picPond.ClientSize.Width,
                picPond.ClientSize.Height);

            AppendLog($"=== Завантажено «{cmbPresetSet.SelectedItem}» ===");
            foreach (string line in logs)
            {
                AppendLog(line);
            }

            RefreshStatsAndRedraw();
        }

        private void RefreshStatsAndRedraw()
        {
            txtStats.Text = simulation.GetMemoryStatisticsReport();
            picPond.Invalidate();
        }

        private void AppendLog(string message)
        {
            txtLog.AppendText(message + Environment.NewLine);
            txtLog.ScrollToCaret();
        }

        private void picPond_Paint(object sender, PaintEventArgs e)
        {
            simulation.RenderPond(e.Graphics, picPond.ClientSize.Width, picPond.ClientSize.Height);
        }

        private void pondTimer_Tick(object sender, EventArgs e)
        {
            simulation.StepSimulation(picPond.ClientSize.Width, picPond.ClientSize.Height);
            picPond.Invalidate();
        }

        private void btnAddSpeciesBatch_Click(object sender, EventArgs e)
        {
            if (cmbSpecies.SelectedItem == null) return;

            string species = cmbSpecies.SelectedItem.ToString();
            int count = (int)numBatchCount.Value;

            string log = simulation.AddFishBatch(
                species,
                count,
                picPond.ClientSize.Width,
                picPond.ClientSize.Height);

            AppendLog(log);
            RefreshStatsAndRedraw();
        }

        private void btnLoadPreset_Click(object sender, EventArgs e)
        {
            ApplySelectedPreset();
        }

        private void btnToggleAnimation_Click(object sender, EventArgs e)
        {
            if (pondTimer.Enabled)
            {
                pondTimer.Stop();
                btnToggleAnimation.Text = "Продовжити рух рибок";
                AppendLog("Анімацію ставка призупинено.");
            }
            else
            {
                pondTimer.Start();
                btnToggleAnimation.Text = "Пауза руху рибок";
                AppendLog("Анімацію ставка відновлено.");
            }
        }

        private void btnClearPond_Click(object sender, EventArgs e)
        {
            simulation.ClearPond();
            AppendLog("Ставок та кеш фабрики FishFlyweightFactory очищено.");
            RefreshStatsAndRedraw();
        }
    }
}
