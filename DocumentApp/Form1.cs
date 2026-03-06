using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DocumentCore;

namespace DocumentApp
{
    public partial class Form1 : Form
    {
        private Button btnAddText;
        private Button btnRemove;
        private Button btnBuild;
        private ListBox listBlocks;
        private RichTextBox txtResult;
        private Button btnAddHeader;

        private DocumentBuilder _builder = new DocumentBuilder();

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.btnAddHeader = new System.Windows.Forms.Button();
            this.btnAddText = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnBuild = new System.Windows.Forms.Button();
            this.listBlocks = new System.Windows.Forms.ListBox();
            this.txtResult = new System.Windows.Forms.RichTextBox();
            this.SuspendLayout();
            // 
            // btnAddHeader
            // 
            this.btnAddHeader.Location = new System.Drawing.Point(12, 12);
            this.btnAddHeader.Name = "btnAddHeader";
            this.btnAddHeader.Size = new System.Drawing.Size(153, 38);
            this.btnAddHeader.TabIndex = 0;
            this.btnAddHeader.Text = "Добавить Заголовок";
            this.btnAddHeader.UseVisualStyleBackColor = true;
            this.btnAddHeader.Click += new System.EventHandler(this.btnAddHeader_Click);
            // 
            // btnAddText
            // 
            this.btnAddText.Location = new System.Drawing.Point(12, 56);
            this.btnAddText.Name = "btnAddText";
            this.btnAddText.Size = new System.Drawing.Size(153, 38);
            this.btnAddText.TabIndex = 1;
            this.btnAddText.Text = "Добавить Текст";
            this.btnAddText.UseVisualStyleBackColor = true;
            this.btnAddText.Click += new System.EventHandler(this.btnAddText_Click);
            // 
            // btnRemove
            // 
            this.btnRemove.Location = new System.Drawing.Point(12, 100);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(153, 38);
            this.btnRemove.TabIndex = 2;
            this.btnRemove.Text = "Удалить выбранный";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // btnBuild
            // 
            this.btnBuild.Location = new System.Drawing.Point(12, 144);
            this.btnBuild.Name = "btnBuild";
            this.btnBuild.Size = new System.Drawing.Size(153, 38);
            this.btnBuild.TabIndex = 3;
            this.btnBuild.Text = "Собрать отчет";
            this.btnBuild.UseVisualStyleBackColor = true;
            this.btnBuild.Click += new System.EventHandler(this.btnBuild_Click);
            //
            // btnAddList
            //
            var btnAddList = new Button();
            btnAddList.Text = "Добавить Список";
            btnAddList.Location = new Point(10, 188);
            btnAddList.Size = new Size(153, 38);
            btnAddList.Click += BtnAddList_Click;
            this.Controls.Add(btnAddList);
            //
            // btnAddTable
            //
            var btnAddTable = new Button();
            btnAddTable.Text = "Добавить Таблица";
            btnAddTable.Location = new Point(10, 232);
            btnAddTable.Size = new Size(153, 38);
            btnAddTable.Click += BtnAddTable_Click;
            this.Controls.Add(btnAddTable);
            // 
            // listBlocks
            // 
            this.listBlocks.FormattingEnabled = true;
            this.listBlocks.Location = new System.Drawing.Point(171, 12);
            this.listBlocks.Name = "listBlocks";
            this.listBlocks.Size = new System.Drawing.Size(239, 264);
            this.listBlocks.TabIndex = 4;
            this.listBlocks.SelectedIndexChanged += new System.EventHandler(this.listBlocks_SelectedIndexChanged);
            // 
            // txtResult
            // 
            this.txtResult.Location = new System.Drawing.Point(12, 282);
            this.txtResult.Name = "txtResult";
            this.txtResult.Size = new System.Drawing.Size(398, 74);
            this.txtResult.TabIndex = 5;
            this.txtResult.Text = "";
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(422, 368);
            this.Controls.Add(this.txtResult);
            this.Controls.Add(this.listBlocks);
            this.Controls.Add(this.btnBuild);
            this.Controls.Add(this.btnRemove);
            this.Controls.Add(this.btnAddText);
            this.Controls.Add(this.btnAddHeader);
            this.Name = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

        }

        private void btnAddHeader_Click(object sender, EventArgs e)
        {
            using (var dialog = new InputDialog("Введите текст заголовка:"))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    IBlock block = new HeaderBlock();
                    block.SetContent(dialog.UserInput);
                    _builder.AddBlock(block);
                    UpdateList();
                }
            }
        }

        // Кнопка добавления текста
        private void btnAddText_Click(object sender, EventArgs e)
        {
            using (var dialog = new InputDialog("Введите текст:"))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    IBlock block = new TextBlock();
                    block.SetContent(dialog.UserInput);
                    _builder.AddBlock(block);
                    UpdateList();
                }
            }
        }

        // Кнопка удаления
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (listBlocks.SelectedIndex != -1)
            {
                _builder.RemoveBlock(listBlocks.SelectedIndex);
                UpdateList();
            }
        }

        // Кнопка сборки отчета
        private void btnBuild_Click(object sender, EventArgs e)
        {
            txtResult.Text = _builder.Build();
        }

        // Обновление списка блоков на экране
        private void UpdateList()
        {
            listBlocks.Items.Clear();
            foreach (var block in _builder.GetBlocks())
            {
                listBlocks.Items.Add(block.GetName());
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void listBlocks_SelectedIndexChanged(object sender, EventArgs e)
        {


        }

        private void BtnAddList_Click(object sender, EventArgs e)
        {
            using (var dialog = new InputDialog("Введите элементы списка (каждый с новой строки):"))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    IBlock block = new ListBlock();
                    block.SetContent(dialog.UserInput);
                    _builder.AddBlock(block);
                    UpdateList();
                }
            }
        }

        private void BtnAddTable_Click(object sender, EventArgs e)
        {
            using (var dialog = new InputDialog("Введите таблицу (ячейки через |, строки с новой строки):\nПример: Ячейка1|Ячейка2\nЯчейка3|Ячейка4"))
            {
                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    IBlock block = new TableBlock();
                    block.SetContent(dialog.UserInput);
                    _builder.AddBlock(block);
                    UpdateList();
                }
            }
        }
    }
}
