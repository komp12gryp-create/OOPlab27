using System.IO;
using System.Security.AccessControl;
using System.Security.Principal;

namespace OOPlab27
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadDrives();
        }

        private void LoadDrives()
        {
            treeView1.Nodes.Clear();
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                TreeNode node = new TreeNode(drive.Name);
                node.Tag = drive;
                if (drive.IsReady)
                {
                    node.Nodes.Add("");
                }
                treeView1.Nodes.Add(node);
            }
        }

        private void treeView1_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            TreeNode node = e.Node;
            node.Nodes.Clear();

            string path = GetNodePath(node);

            try
            {
                string filterDir = textBoxFilterDir.Text.Trim();
                if (string.IsNullOrEmpty(filterDir)) filterDir = "*";

                string[] dirs = Directory.GetDirectories(path, filterDir);
                foreach (string dir in dirs)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(dir);
                    TreeNode childNode = new TreeNode(dirInfo.Name);
                    childNode.Tag = dirInfo;
                    try
                    {
                        if (dirInfo.GetDirectories().Length > 0 || dirInfo.GetFiles().Length > 0)
                        {
                            childNode.Nodes.Add("");
                        }
                    }
                    catch
                    {
                        childNode.Nodes.Add("");
                    }
                    node.Nodes.Add(childNode);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Доступ до каталогу заборонено.", "Помилка доступу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            TreeNode node = e.Node;
            string path = GetNodePath(node);

            if (node.Tag is DriveInfo drive)
            {
                ShowDriveProperties(drive);
            }
            else if (node.Tag is DirectoryInfo dirInfo)
            {
                ShowDirectoryProperties(dirInfo);
            }

            LoadDirectoryContent(path);
        }

        private string GetNodePath(TreeNode node)
        {
            if (node.Tag is DriveInfo drive)
            {
                return drive.Name;
            }
            else if (node.Tag is DirectoryInfo dirInfo)
            {
                return dirInfo.FullName;
            }
            return node.FullPath;
        }

        private void LoadDirectoryContent(string path)
        {
            listView1.Items.Clear();

            try
            {
                string filterDir = textBoxFilterDir.Text.Trim();
                if (string.IsNullOrEmpty(filterDir)) filterDir = "*";

                string filterFile = textBoxFilterFile.Text.Trim();
                if (string.IsNullOrEmpty(filterFile)) filterFile = "*.*";

                string[] dirs = Directory.GetDirectories(path, filterDir);
                foreach (string dir in dirs)
                {
                    DirectoryInfo dirInfo = new DirectoryInfo(dir);
                    ListViewItem item = new ListViewItem(dirInfo.Name);
                    item.SubItems.Add("Каталог");
                    item.SubItems.Add("");
                    item.SubItems.Add(dirInfo.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    item.Tag = dirInfo;
                    listView1.Items.Add(item);
                }

                string[] files = Directory.GetFiles(path, filterFile);
                foreach (string file in files)
                {
                    FileInfo fileInfo = new FileInfo(file);
                    ListViewItem item = new ListViewItem(fileInfo.Name);
                    item.SubItems.Add(fileInfo.Extension);
                    item.SubItems.Add(FormatFileSize(fileInfo.Length));
                    item.SubItems.Add(fileInfo.LastWriteTime.ToString("dd.MM.yyyy HH:mm"));
                    item.Tag = fileInfo;
                    listView1.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                MessageBox.Show("Доступ до каталогу заборонено.", "Помилка доступу",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return bytes + " Б";
            if (bytes < 1024 * 1024) return (bytes / 1024.0).ToString("F1") + " КБ";
            if (bytes < 1024 * 1024 * 1024) return (bytes / (1024.0 * 1024)).ToString("F1") + " МБ";
            return (bytes / (1024.0 * 1024 * 1024)).ToString("F1") + " ГБ";
        }

        private void ShowDriveProperties(DriveInfo drive)
        {
            string info = "";
            info += $"Назва диску: {drive.Name}\r\n";
            info += $"Тип диску: {drive.DriveType}\r\n";
            if (drive.IsReady)
            {
                info += $"Файлова система: {drive.DriveFormat}\r\n";
                info += $"Мітка тома: {drive.VolumeLabel}\r\n";
                info += $"Загальний розмір: {FormatFileSize(drive.TotalSize)}\r\n";
                info += $"Вільний простір: {FormatFileSize(drive.TotalFreeSpace)}\r\n";
                info += $"Доступний простір: {FormatFileSize(drive.AvailableFreeSpace)}\r\n";
                info += $"Кореневий каталог: {drive.RootDirectory}\r\n";
            }
            else
            {
                info += "Диск не готовий.\r\n";
            }
            labelProperties.Text = info;
            groupBoxProperties.Text = "Властивості диску";
        }

        private void ShowDirectoryProperties(DirectoryInfo dirInfo)
        {
            string info = "";
            info += $"Назва: {dirInfo.Name}\r\n";
            info += $"Повний шлях: {dirInfo.FullName}\r\n";
            info += $"Час створення: {dirInfo.CreationTime}\r\n";
            info += $"Час останнього доступу: {dirInfo.LastAccessTime}\r\n";
            info += $"Час останньої зміни: {dirInfo.LastWriteTime}\r\n";
            info += $"Батьківський каталог: {dirInfo.Parent}\r\n";
            info += $"Кореневий каталог: {dirInfo.Root}\r\n";
            info += $"Атрибути: {dirInfo.Attributes}\r\n";
            labelProperties.Text = info;
            groupBoxProperties.Text = "Властивості каталогу";
        }

        private void ShowFileProperties(FileInfo fileInfo)
        {
            string info = "";
            info += $"Назва: {fileInfo.Name}\r\n";
            info += $"Повний шлях: {fileInfo.FullName}\r\n";
            info += $"Розширення: {fileInfo.Extension}\r\n";
            info += $"Розмір: {FormatFileSize(fileInfo.Length)}\r\n";
            info += $"Час створення: {fileInfo.CreationTime}\r\n";
            info += $"Час останнього доступу: {fileInfo.LastAccessTime}\r\n";
            info += $"Час останньої зміни: {fileInfo.LastWriteTime}\r\n";
            info += $"Каталог: {fileInfo.DirectoryName}\r\n";
            info += $"Атрибути: {fileInfo.Attributes}\r\n";
            info += $"Тільки для читання: {fileInfo.IsReadOnly}\r\n";
            labelProperties.Text = info;
            groupBoxProperties.Text = "Властивості файлу";
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            ListViewItem selected = listView1.SelectedItems[0];

            if (selected.Tag is DirectoryInfo dirInfo)
            {
                ShowDirectoryProperties(dirInfo);
                ShowSecurityInfo(dirInfo.FullName, false);
                ClearPreview();
            }
            else if (selected.Tag is FileInfo fileInfo)
            {
                ShowFileProperties(fileInfo);
                ShowSecurityInfo(fileInfo.FullName, true);
                ShowPreview(fileInfo);
            }
        }

        private void listView1_DoubleClick(object sender, EventArgs e)
        {
            if (listView1.SelectedItems.Count == 0) return;

            ListViewItem selected = listView1.SelectedItems[0];

            if (selected.Tag is DirectoryInfo dirInfo)
            {
                TreeNode currentNode = treeView1.SelectedNode;
                if (currentNode != null)
                {
                    currentNode.Expand();
                    foreach (TreeNode child in currentNode.Nodes)
                    {
                        if (child.Text == dirInfo.Name)
                        {
                            treeView1.SelectedNode = child;
                            break;
                        }
                    }
                }
            }
        }

        private void ShowPreview(FileInfo fileInfo)
        {
            string ext = fileInfo.Extension.ToLower();
            string[] imageExtensions = { ".jpg", ".jpeg", ".png", ".bmp", ".gif", ".ico", ".tiff", ".webp" };
            string[] textExtensions = { ".txt", ".cs", ".xml", ".json", ".html", ".css", ".js", ".log", ".csv", ".md", ".ini", ".cfg", ".config" };

            if (Array.IndexOf(imageExtensions, ext) >= 0)
            {
                ShowImagePreview(fileInfo.FullName);
            }
            else if (Array.IndexOf(textExtensions, ext) >= 0)
            {
                ShowTextPreview(fileInfo.FullName);
            }
            else
            {
                ClearPreview();
            }
        }

        private void ShowImagePreview(string path)
        {
            try
            {
                richTextBox1.Visible = false;
                pictureBox1.Visible = true;
                using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    pictureBox1.Image?.Dispose();
                    pictureBox1.Image = Image.FromStream(fs);
                }
                tabControl1.SelectedTab = tabPagePreview;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка завантаження зображення: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowTextPreview(string path)
        {
            try
            {
                pictureBox1.Visible = false;
                richTextBox1.Visible = true;
                richTextBox1.Text = File.ReadAllText(path);
                tabControl1.SelectedTab = tabPagePreview;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка читання файлу: " + ex.Message,
                    "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearPreview()
        {
            pictureBox1.Image?.Dispose();
            pictureBox1.Image = null;
            pictureBox1.Visible = false;
            richTextBox1.Text = "";
            richTextBox1.Visible = false;
        }

        private void ShowSecurityInfo(string path, bool isFile)
        {
            listViewSecurity.Items.Clear();

            try
            {
                FileSystemSecurity security;

                if (isFile)
                {
                    FileInfo fi = new FileInfo(path);
                    security = fi.GetAccessControl();
                }
                else
                {
                    DirectoryInfo di = new DirectoryInfo(path);
                    security = di.GetAccessControl();
                }

                AuthorizationRuleCollection rules = security.GetAccessRules(true, true, typeof(NTAccount));

                foreach (FileSystemAccessRule rule in rules)
                {
                    ListViewItem item = new ListViewItem(rule.IdentityReference.ToString());
                    item.SubItems.Add(rule.FileSystemRights.ToString());
                    item.SubItems.Add(rule.AccessControlType.ToString());
                    listViewSecurity.Items.Add(item);
                }
            }
            catch (UnauthorizedAccessException)
            {
                ListViewItem item = new ListViewItem("Доступ заборонено");
                item.SubItems.Add("");
                item.SubItems.Add("");
                listViewSecurity.Items.Add(item);
            }
            catch (Exception ex)
            {
                ListViewItem item = new ListViewItem("Помилка: " + ex.Message);
                item.SubItems.Add("");
                item.SubItems.Add("");
                listViewSecurity.Items.Add(item);
            }
        }

        private void buttonApplyFilter_Click(object sender, EventArgs e)
        {
            TreeNode selectedNode = treeView1.SelectedNode;
            if (selectedNode != null)
            {
                string path = GetNodePath(selectedNode);
                LoadDirectoryContent(path);
            }
        }
    }
}
