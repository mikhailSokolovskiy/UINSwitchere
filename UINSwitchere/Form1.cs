using System;
using System.Windows.Forms;
using System.Xml;
using System.IO;
using ClosedXML.Excel;

namespace UINSwitchere;

public partial class Form1 : Form
{
    private string file1Path = "";
    private string file2Path = "";
    private string file3Path = "";

    public Form1()
    {
        InitializeComponent();
    }

    private void button1_Click(object sender, EventArgs e)
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();

        // Настройки диалога (опционально)
        openFileDialog.Filter = "Файл (*.xml)|*.xml|Все файлы (*.*)|*.*";
        openFileDialog.Title = "Выберите файл";

        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            file1Path = openFileDialog.FileName;
            textBox1.Text = file1Path;
        }
    }

    private void button2_Click(object sender, EventArgs e)
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();

        openFileDialog.Filter = "Файл (*.xml)|*.xml|Все файлы (*.*)|*.*";
        openFileDialog.Title = "Выберите файл";

        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            file2Path = openFileDialog.FileName;
            textBox2.Text = file2Path;
        }
    }

    private void button4_Click(object sender, EventArgs e)
    {
        OpenFileDialog openFileDialog = new OpenFileDialog();

        openFileDialog.Filter =
            "Excel файлы (*.xlsx;*.xls;*.xlsm)|*.xlsx;*.xls;*.xlsm|" + "Все файлы (*.*)|*.*";

        openFileDialog.Title = "Выберите файл";

        if (openFileDialog.ShowDialog() == DialogResult.OK)
        {
            file3Path = openFileDialog.FileName;
            textBox3.Text = file3Path;
        }
    }

    private void button3_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(file1Path) || string.IsNullOrEmpty(file2Path))
        {
            MessageBox.Show("Выберите оба файла!");
            return;
        }

        try
        {
            XmlDocument xml1 = new XmlDocument();
            xml1.Load(file1Path);

            XmlDocument xml2 = new XmlDocument();
            xml2.Load(file2Path);

            int updatedCount = 0;

            // 1. Собираем словарь Артикул -> Ref из файла 2
            Dictionary<string, string> artikulToRef =
                new Dictionary<string, string>();

            XmlNodeList artikulNodes2 =
                xml2.SelectNodes("//*[local-name()='Артикул']");

            foreach (XmlNode artikulNode2 in artikulNodes2)
            {
                string artikul = artikulNode2.InnerText.Trim();
                if (string.IsNullOrWhiteSpace(artikul))
                    continue;

                XmlNode parent2 = artikulNode2.ParentNode;
                XmlNode refNode = null;

                // ищем Ref выше по дереву
                while (parent2 != null)
                {
                    refNode = parent2.SelectSingleNode("*[local-name()='Ref']");
                    if (refNode != null)
                        break;

                    parent2 = parent2.ParentNode;
                }

                if (refNode != null)
                {
                    string refValue = refNode.InnerText.Trim();

                    if (!artikulToRef.ContainsKey(artikul))
                        artikulToRef.Add(artikul, refValue);
                }
            }

            // 2. Обрабатываем первый файл
            XmlNodeList artikulNodes1 =
                xml1.SelectNodes("//*[local-name()='Артикул']");

            foreach (XmlNode artikulNode in artikulNodes1)
            {
                string artikul = artikulNode.InnerText.Trim();
                if (string.IsNullOrWhiteSpace(artikul))
                    continue;

                if (!artikulToRef.TryGetValue(artikul, out string newRef))
                    continue;

                XmlNode parent = artikulNode.ParentNode;
                XmlNode ssylkaNode = null;

                // ищем ближайшую Ссылка вверх по дереву
                while (parent != null)
                {
                    ssylkaNode = parent.SelectSingleNode("*[local-name()='Ссылка']");
                    if (ssylkaNode != null)
                        break;

                    parent = parent.ParentNode;
                }

                if (ssylkaNode != null)
                {
                    ssylkaNode.InnerText = newRef;
                    updatedCount++;
                }
            }

            // 3. Сохраняем новый файл
            string directory = Path.GetDirectoryName(file1Path);
            string fileName = Path.GetFileNameWithoutExtension(file1Path);
            string extension = Path.GetExtension(file1Path);

            string newFilePath = Path.Combine(
                directory,
                fileName + " (обработан)" + extension);

            // 4. Дополнительная замена ссылок из Excel
            if (!string.IsNullOrEmpty(file3Path) && File.Exists(file3Path))
            {
                Dictionary<string, string> refReplace =
                    new Dictionary<string, string>();

                using (var workbook = new XLWorkbook(file3Path))
                {
                    var worksheet = workbook.Worksheets.First();

                    // идём по всем заполненным строкам
                    foreach (var row in worksheet.RowsUsed())
                    {
                        string oldRef = row.Cell(1).GetString().Trim(); // колонка A
                        string newRef = row.Cell(2).GetString().Trim(); // колонка B

                        if (string.IsNullOrWhiteSpace(oldRef) ||
                            string.IsNullOrWhiteSpace(newRef))
                            continue;

                        if (!refReplace.ContainsKey(oldRef))
                            refReplace.Add(oldRef, newRef);
                    }
                }

                // ищем ВСЕ узлы Ссылка в документе
                XmlNodeList linkNodes =
                    xml1.SelectNodes("//*[local-name()='Ссылка']");

                foreach (XmlNode linkNode in linkNodes)
                {
                    string currentRef = linkNode.InnerText.Trim();

                    if (refReplace.TryGetValue(currentRef, out string newRef))
                    {
                        linkNode.InnerText = newRef;
                    }
                }
            }

            xml1.Save(newFilePath);

            MessageBox.Show(
                $"Обновлено ссылок: {updatedCount}\nСохранено: {newFilePath}");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Ошибка: " + ex.Message);
        }
    }
}