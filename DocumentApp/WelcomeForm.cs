using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DocumentApp
{
    public partial class WelcomeForm : Form
    {
        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblDescription;
        private Label lblVersion;
        private Button btnStart;
        private Button btnExit;

        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // === НАСТРОЙКА ФОРМЫ ===
            this.Text = "Конструктор документов";
            this.Size = new Size(600, 550);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.BackColor = Color.FromArgb(248, 248, 248);

            // === ЗАГОЛОВОК ===
            lblTitle = new Label();
            lblTitle.Text = "📄 Конструктор Документов";
            lblTitle.Font = new Font("Segoe UI", 24, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(0, 120, 215);
            lblTitle.AutoSize = true;
            lblTitle.Location = new Point(150, 50);

            // === ПОДЗАГОЛОВОК ===
            lblSubtitle = new Label();
            lblSubtitle.Text = "Создавайте структурированные документы легко!";
            lblSubtitle.Font = new Font("Segoe UI", 12);
            lblSubtitle.ForeColor = Color.FromArgb(100, 100, 100);
            lblSubtitle.AutoSize = true;
            lblSubtitle.Location = new Point(140, 95);

            // === ОПИСАНИЕ ===
            lblDescription = new Label();
            lblDescription.Text =
                "Эта программа позволяет создавать документы из различных блоков:\n\n" +
                "📄 Заголовки\n" +
                "📝 Текстовые блоки\n" +
                "📑 Маркированные списки\n" +
                "📊 Таблицы\n\n" +
                "Вы можете сохранять документы в файлы и загружать их позже.";
            lblDescription.Font = new Font("Segoe UI", 10);
            lblDescription.ForeColor = Color.FromArgb(60, 60, 60);
            lblDescription.Location = new Point(80, 150);
            lblDescription.Size = new Size(440, 180);
            lblDescription.TextAlign = ContentAlignment.TopLeft;

            // === ВЕРСИЯ ===
            lblVersion = new Label();
            lblVersion.Text = "Версия 2.0 | Лабораторная работа по ООП";
            lblVersion.Font = new Font("Segoe UI", 9);
            lblVersion.ForeColor = Color.FromArgb(150, 150, 150);
            lblVersion.AutoSize = true;
            lblVersion.Location = new Point(170, 350);

            // === КНОПКА "НАЧАТЬ РАБОТУ" ===
            btnStart = new Button();
            btnStart.Text = "▶ Начать работу";
            btnStart.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            btnStart.Size = new Size(200, 50);
            btnStart.Location = new Point(200, 400);
            btnStart.BackColor = Color.FromArgb(0, 120, 215);
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;
            btnStart.Cursor = Cursors.Hand;
            btnStart.Click += BtnStart_Click;

            // === КНОПКА "ВЫХОД" ===
            btnExit = new Button();
            btnExit.Text = "✕ Выход";
            btnExit.Font = new Font("Segoe UI", 10);
            btnExit.Size = new Size(120, 35);
            btnExit.Location = new Point(240, 455);
            btnExit.BackColor = Color.FromArgb(220, 53, 69);
            btnExit.ForeColor = Color.White;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Cursor = Cursors.Hand;
            btnExit.Click += BtnExit_Click;

            // === ДОБАВЛЯЕМ ЭЛЕМЕНТЫ НА ФОРМУ ===
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblSubtitle);
            this.Controls.Add(lblDescription);
            this.Controls.Add(lblVersion);
            this.Controls.Add(btnStart);
            this.Controls.Add(btnExit);
        }

        private void BtnStart_Click(object sender, EventArgs e)
        {
            // Открываем главную форму
            Form1 mainForm = new Form1();
            mainForm.Show();

            // Скрываем Welcome форму
            this.Hide();
        }

        private void BtnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
