namespace OOPlab27
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            splitContainer1 = new SplitContainer();
            treeView1 = new TreeView();
            splitContainer2 = new SplitContainer();
            tabControl1 = new TabControl();
            tabPageContent = new TabPage();
            panelFilter = new Panel();
            labelFilterDir = new Label();
            textBoxFilterDir = new TextBox();
            labelFilterFile = new Label();
            textBoxFilterFile = new TextBox();
            buttonApplyFilter = new Button();
            listView1 = new ListView();
            columnHeaderName = new ColumnHeader();
            columnHeaderType = new ColumnHeader();
            columnHeaderSize = new ColumnHeader();
            columnHeaderModified = new ColumnHeader();
            tabPagePreview = new TabPage();
            pictureBox1 = new PictureBox();
            richTextBox1 = new RichTextBox();
            tabPageSecurity = new TabPage();
            listViewSecurity = new ListView();
            columnHeaderIdentity = new ColumnHeader();
            columnHeaderRights = new ColumnHeader();
            columnHeaderAccessType = new ColumnHeader();
            groupBoxProperties = new GroupBox();
            labelProperties = new Label();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPageContent.SuspendLayout();
            panelFilter.SuspendLayout();
            tabPagePreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            tabPageSecurity.SuspendLayout();
            groupBoxProperties.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(treeView1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(splitContainer2);
            splitContainer1.Size = new Size(984, 561);
            splitContainer1.SplitterDistance = 250;
            splitContainer1.TabIndex = 0;
            // 
            // treeView1
            // 
            treeView1.Dock = DockStyle.Fill;
            treeView1.Location = new Point(0, 0);
            treeView1.Name = "treeView1";
            treeView1.Size = new Size(250, 561);
            treeView1.TabIndex = 0;
            treeView1.BeforeExpand += treeView1_BeforeExpand;
            treeView1.AfterSelect += treeView1_AfterSelect;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(tabControl1);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(groupBoxProperties);
            splitContainer2.Size = new Size(730, 561);
            splitContainer2.SplitterDistance = 380;
            splitContainer2.TabIndex = 0;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPageContent);
            tabControl1.Controls.Add(tabPagePreview);
            tabControl1.Controls.Add(tabPageSecurity);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(730, 380);
            tabControl1.TabIndex = 0;
            // 
            // tabPageContent
            // 
            tabPageContent.Controls.Add(listView1);
            tabPageContent.Controls.Add(panelFilter);
            tabPageContent.Location = new Point(4, 24);
            tabPageContent.Name = "tabPageContent";
            tabPageContent.Padding = new Padding(3);
            tabPageContent.Size = new Size(722, 352);
            tabPageContent.TabIndex = 0;
            tabPageContent.Text = "Вміст";
            tabPageContent.UseVisualStyleBackColor = true;
            // 
            // panelFilter
            // 
            panelFilter.Controls.Add(labelFilterDir);
            panelFilter.Controls.Add(textBoxFilterDir);
            panelFilter.Controls.Add(labelFilterFile);
            panelFilter.Controls.Add(textBoxFilterFile);
            panelFilter.Controls.Add(buttonApplyFilter);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Location = new Point(3, 3);
            panelFilter.Name = "panelFilter";
            panelFilter.Size = new Size(716, 30);
            panelFilter.TabIndex = 0;
            // 
            // labelFilterDir
            // 
            labelFilterDir.AutoSize = true;
            labelFilterDir.Location = new Point(3, 6);
            labelFilterDir.Name = "labelFilterDir";
            labelFilterDir.Size = new Size(91, 15);
            labelFilterDir.TabIndex = 0;
            labelFilterDir.Text = "Фільтр каталогів:";
            // 
            // textBoxFilterDir
            // 
            textBoxFilterDir.Location = new Point(100, 3);
            textBoxFilterDir.Name = "textBoxFilterDir";
            textBoxFilterDir.Size = new Size(120, 23);
            textBoxFilterDir.TabIndex = 1;
            textBoxFilterDir.Text = "*";
            // 
            // labelFilterFile
            // 
            labelFilterFile.AutoSize = true;
            labelFilterFile.Location = new Point(230, 6);
            labelFilterFile.Name = "labelFilterFile";
            labelFilterFile.Size = new Size(83, 15);
            labelFilterFile.TabIndex = 2;
            labelFilterFile.Text = "Фільтр файлів:";
            // 
            // textBoxFilterFile
            // 
            textBoxFilterFile.Location = new Point(319, 3);
            textBoxFilterFile.Name = "textBoxFilterFile";
            textBoxFilterFile.Size = new Size(120, 23);
            textBoxFilterFile.TabIndex = 3;
            textBoxFilterFile.Text = "*.*";
            // 
            // buttonApplyFilter
            // 
            buttonApplyFilter.Location = new Point(450, 2);
            buttonApplyFilter.Name = "buttonApplyFilter";
            buttonApplyFilter.Size = new Size(100, 25);
            buttonApplyFilter.TabIndex = 4;
            buttonApplyFilter.Text = "Застосувати";
            buttonApplyFilter.UseVisualStyleBackColor = true;
            buttonApplyFilter.Click += buttonApplyFilter_Click;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeaderName, columnHeaderType, columnHeaderSize, columnHeaderModified });
            listView1.Dock = DockStyle.Fill;
            listView1.FullRowSelect = true;
            listView1.Location = new Point(3, 33);
            listView1.Name = "listView1";
            listView1.Size = new Size(716, 316);
            listView1.TabIndex = 1;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.SelectedIndexChanged += listView1_SelectedIndexChanged;
            listView1.DoubleClick += listView1_DoubleClick;
            // 
            // columnHeaderName
            // 
            columnHeaderName.Text = "Ім'я";
            columnHeaderName.Width = 250;
            // 
            // columnHeaderType
            // 
            columnHeaderType.Text = "Тип";
            columnHeaderType.Width = 100;
            // 
            // columnHeaderSize
            // 
            columnHeaderSize.Text = "Розмір";
            columnHeaderSize.Width = 100;
            // 
            // columnHeaderModified
            // 
            columnHeaderModified.Text = "Дата зміни";
            columnHeaderModified.Width = 150;
            // 
            // tabPagePreview
            // 
            tabPagePreview.Controls.Add(pictureBox1);
            tabPagePreview.Controls.Add(richTextBox1);
            tabPagePreview.Location = new Point(4, 24);
            tabPagePreview.Name = "tabPagePreview";
            tabPagePreview.Padding = new Padding(3);
            tabPagePreview.Size = new Size(722, 352);
            tabPagePreview.TabIndex = 1;
            tabPagePreview.Text = "Перегляд";
            tabPagePreview.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(716, 346);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            pictureBox1.Visible = false;
            // 
            // richTextBox1
            // 
            richTextBox1.Dock = DockStyle.Fill;
            richTextBox1.Location = new Point(3, 3);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.ReadOnly = true;
            richTextBox1.Size = new Size(716, 346);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            richTextBox1.Visible = false;
            // 
            // tabPageSecurity
            // 
            tabPageSecurity.Controls.Add(listViewSecurity);
            tabPageSecurity.Location = new Point(4, 24);
            tabPageSecurity.Name = "tabPageSecurity";
            tabPageSecurity.Padding = new Padding(3);
            tabPageSecurity.Size = new Size(722, 352);
            tabPageSecurity.TabIndex = 2;
            tabPageSecurity.Text = "Безпека";
            tabPageSecurity.UseVisualStyleBackColor = true;
            // 
            // listViewSecurity
            // 
            listViewSecurity.Columns.AddRange(new ColumnHeader[] { columnHeaderIdentity, columnHeaderRights, columnHeaderAccessType });
            listViewSecurity.Dock = DockStyle.Fill;
            listViewSecurity.FullRowSelect = true;
            listViewSecurity.Location = new Point(3, 3);
            listViewSecurity.Name = "listViewSecurity";
            listViewSecurity.Size = new Size(716, 346);
            listViewSecurity.TabIndex = 0;
            listViewSecurity.UseCompatibleStateImageBehavior = false;
            listViewSecurity.View = View.Details;
            // 
            // columnHeaderIdentity
            // 
            columnHeaderIdentity.Text = "Користувач/Група";
            columnHeaderIdentity.Width = 250;
            // 
            // columnHeaderRights
            // 
            columnHeaderRights.Text = "Права";
            columnHeaderRights.Width = 250;
            // 
            // columnHeaderAccessType
            // 
            columnHeaderAccessType.Text = "Тип доступу";
            columnHeaderAccessType.Width = 120;
            // 
            // groupBoxProperties
            // 
            groupBoxProperties.Controls.Add(labelProperties);
            groupBoxProperties.Dock = DockStyle.Fill;
            groupBoxProperties.Location = new Point(0, 0);
            groupBoxProperties.Name = "groupBoxProperties";
            groupBoxProperties.Size = new Size(730, 177);
            groupBoxProperties.TabIndex = 0;
            groupBoxProperties.TabStop = false;
            groupBoxProperties.Text = "Властивості";
            // 
            // labelProperties
            // 
            labelProperties.Dock = DockStyle.Fill;
            labelProperties.Location = new Point(3, 19);
            labelProperties.Name = "labelProperties";
            labelProperties.Padding = new Padding(5);
            labelProperties.Size = new Size(724, 155);
            labelProperties.TabIndex = 0;
            labelProperties.Text = "";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 561);
            Controls.Add(splitContainer1);
            Name = "Form1";
            Text = "Файловий менеджер";
            Load += Form1_Load;
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPageContent.ResumeLayout(false);
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            tabPagePreview.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            tabPageSecurity.ResumeLayout(false);
            groupBoxProperties.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private TreeView treeView1;
        private SplitContainer splitContainer2;
        private TabControl tabControl1;
        private TabPage tabPageContent;
        private Panel panelFilter;
        private Label labelFilterDir;
        private TextBox textBoxFilterDir;
        private Label labelFilterFile;
        private TextBox textBoxFilterFile;
        private Button buttonApplyFilter;
        private ListView listView1;
        private ColumnHeader columnHeaderName;
        private ColumnHeader columnHeaderType;
        private ColumnHeader columnHeaderSize;
        private ColumnHeader columnHeaderModified;
        private TabPage tabPagePreview;
        private PictureBox pictureBox1;
        private RichTextBox richTextBox1;
        private TabPage tabPageSecurity;
        private ListView listViewSecurity;
        private ColumnHeader columnHeaderIdentity;
        private ColumnHeader columnHeaderRights;
        private ColumnHeader columnHeaderAccessType;
        private GroupBox groupBoxProperties;
        private Label labelProperties;
    }
}
