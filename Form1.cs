using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

using static Wul.ClassCelebrate;

namespace Wul
{
    public partial class Form1 : Form
    {
        private List<ConfettiParticle> particles = new List<ConfettiParticle>();
        private Timer confettiTimer;

        public Form1()
        {
            InitializeComponent();
            // Включаем двойную буферизацию для плавной анимации
            this.DoubleBuffered = true;

            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.FlatAppearance.BorderSize = 0;
            button3.FlatStyle = FlatStyle.Flat;
            button3.FlatAppearance.BorderSize = 0;

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox2.SizeMode = PictureBoxSizeMode.Zoom;

            confettiTimer = new Timer();
            confettiTimer.Interval = 16;
            confettiTimer.Tick += ConfettiTimer_Tick;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OutputLabel.Text = "😎Не будь пепе шнеле, чтобы ватафа🤯\nИди за мечтой как Стейси и её футболист Боб";

            LoadAndShowImages("Kitty1", "Kitty2");
            LaunchSideConfetti();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OutputLabel.Text = "😏С днем твоего рождения, малышарик🤭";
            LoadAndShowImages("Kitty3", "Kitty4");
            LaunchCenterExplosion();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OutputLabel.Text = "😍Пусть звёзды затмятся твоим огнём🤭\nТы всегда крут, дружище";
            LoadAndShowImages("Kitty5", "Kitty6");
            LaunchCenterExplosion();
        }

        private void ClsBut_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LaunchSideConfetti()
        {
            for (int i = 0; i < 50; i++)
                particles.Add(new ConfettiParticle(0, this.Height / 2, true));
            for (int i = 0; i < 50; i++)
                particles.Add(new ConfettiParticle(this.Width, this.Height / 2, false));

            if (!confettiTimer.Enabled) confettiTimer.Start();
        }

        private void LaunchCenterExplosion()
        {
            float centerX = this.Width / 2;
            float centerY = this.Height / 2;
            for (int i = 0; i < 100; i++)
                particles.Add(new ConfettiParticle(centerX, centerY));

            if (!confettiTimer.Enabled) confettiTimer.Start();
        }

        private void ConfettiTimer_Tick(object sender, EventArgs e)
        {
            foreach (var p in particles) p.Update();
            particles.RemoveAll(p => !p.IsActive);

            if (particles.Count == 0)
                confettiTimer.Stop();
            else
                this.Invalidate(); // Перерисовываем всю форму
        }

        // Рисуем конфетти ПОВЕРХ фона, но ПОД контролами
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            // Рисуем частицы
            foreach (var p in particles)
            {
                p.Draw(e.Graphics);
            }
        }
        /*
        private void LoadAndShowImages(string name1, string name2)
        {
            try
            {
                // Поднимаемся из bin/Debug/ на два уровня вверх к корню проекта
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string projectRoot = Path.GetFullPath(Path.Combine(basePath, @"..\.."));

                string path1 = Path.Combine(projectRoot, "Resources", $"{name1}.jpg");
                string path2 = Path.Combine(projectRoot, "Resources", $"{name2}.jpg");

                if (File.Exists(path1))
                    pictureBox1.Image = Image.FromFile(path1);
                else
                    MessageBox.Show($"Не найден: {path1}");

                if (File.Exists(path2))
                    pictureBox2.Image = Image.FromFile(path2);
                else
                    MessageBox.Show($"Не найден: {path2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }*/
        private void LoadAndShowImages(string name1, string name2)
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string path1 = Path.Combine(basePath, "Resources", $"{name1}.jpg");
                string path2 = Path.Combine(basePath, "Resources", $"{name2}.jpg");

                if (File.Exists(path1))
                    pictureBox1.Image = Image.FromFile(path1);
                else
                    MessageBox.Show($"Не найден: {path1}");

                if (File.Exists(path2))
                    pictureBox2.Image = Image.FromFile(path2);
                else
                    MessageBox.Show($"Не найден: {path2}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        int label2Click = 0;
        private void OutputLabel2_Click(object sender, EventArgs e)
        {
            label2Click++;
            if (label2Click == 11) { label2Click = 0; LaunchCenterExplosion(); LaunchSideConfetti(); }

            switch (label2Click)
            {
                case 0:
                    OutputLabel2.Text = "🎉";
                    break;
                case 1:
                    OutputLabel2.Text = "( ˶o˶˶o˶) !!";
                    break;

                case 2:
                    OutputLabel2.Text = "✨";
                    break;
                case 3:
                    OutputLabel2.Text = "🥳";
                    break;

                case 4:
                    OutputLabel2.Text = "⊹₊⋆🎊⊹₊⋆";
                    break;
                case 5:
                    OutputLabel2.Text = "(˶˃⤙˂˶)";
                    break;

                case 6:
                    OutputLabel2.Text = "🎁";
                    break;

                case 7:
                    OutputLabel2.Text = "🤩";
                    break;
                case 8:
                    OutputLabel2.Text = "♬⋆.˚.⋆♬";
                    break;
                case 9:
                    OutputLabel2.Text = "🍓🍡🍬🍭";
                    break;
                case 10:
                    OutputLabel2.Text = "ꉂ(˵˃ ᗜ ˂˵)";
                    break;


            }
        }
    }
}