using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SortingApp.Algorithms;
using SortingApp.Generators;
using SortingApp.Helpers;
using SortingApp.Models;

namespace SortingApp
{
    /// <summary>
    /// Представляє головне вікно програми для порівняння та візуалізації алгоритмів сортування.
    /// </summary>
    public partial class MainForm : Form
    {
        private NumericUpDown nudSize;
        private ComboBox cmbType;
        private TextBox txtMin, txtMax;
        private ComboBox cmbAlgorithm;
        private Button btnGenerate, btnSort, btnCompare, btnVisualize, btnSave;
        private TextBox txtManualInput;
        private Button btnLoadManual;
        private DataGridView dgvArray;
        private PictureBox pbChart;
        private TextBox txtResults;
        private Label lblStatus;

        /// <summary>Поточний масив цілих чисел, з яким працює програма.</summary>
        private int[] currentArray;
        private readonly ArrayGenerator generator = new ArrayGenerator();

        /// <summary>
        /// Ініціалізує новий екземпляр класу <see cref="MainForm"/>.
        /// </summary>
        public MainForm()
        {
            InitializeUI();
        }

        /// <summary>
        /// Створює та налаштовує всі графічні компоненти форми.
        /// </summary>
        private void InitializeUI()
        {
            this.Text = "Упорядкування масивів – Алгоритми внутрішнього сортування";
            this.Size = new Size(1200, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            Panel pnlControl = new Panel
            {
                Dock = DockStyle.Top,
                Height = 220,
                BackColor = Color.FromArgb(245, 245, 245)
            };
            this.Controls.Add(pnlControl);

            int y = 20;


            Label lblSize = new Label
            {
                Text = "Розмір масиву (100–50000):",
                Location = new Point(20, y),
                AutoSize = true
            };
            pnlControl.Controls.Add(lblSize);

            nudSize = new NumericUpDown
            {
                Minimum = 100,
                Maximum = 50000,
                Value = 1000,
                Location = new Point(220, y - 3),
                Width = 120
            };
            pnlControl.Controls.Add(nudSize);

            y += 40;

            Label lblType = new Label
            {
                Text = "Тип генерації:",
                Location = new Point(20, y),
                AutoSize = true
            };
            pnlControl.Controls.Add(lblType);

            cmbType = new ComboBox
            {
                Location = new Point(220, y - 3),
                Width = 180,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbType.Items.AddRange(new[] { "Випадковий", "Впорядкований", "Зворотно впорядкований" });
            cmbType.SelectedIndex = 0;
            pnlControl.Controls.Add(cmbType);

            y += 40;

            Label lblRange = new Label
            {
                Text = "Діапазон [min; max]:",
                Location = new Point(20, y),
                AutoSize = true
            };
            pnlControl.Controls.Add(lblRange);

            txtMin = new TextBox { Text = "1", Location = new Point(220, y - 3), Width = 80 };
            txtMax = new TextBox { Text = "10000", Location = new Point(310, y - 3), Width = 80 };
            pnlControl.Controls.Add(txtMin);
            pnlControl.Controls.Add(txtMax);

            y += 40;

            Label lblAlgo = new Label
            {
                Text = "Алгоритм:",
                Location = new Point(20, y),
                AutoSize = true
            };
            pnlControl.Controls.Add(lblAlgo);

            cmbAlgorithm = new ComboBox
            {
                Location = new Point(220, y - 3),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbAlgorithm.Items.AddRange(new[]
            {
                "Швидке сортування (Quick Sort)",
                "Пірамідальне (Heap Sort)",
                "Плавне (Smooth Sort)",
                "Інтроспективне (Intro Sort)"
            });
            cmbAlgorithm.SelectedIndex = 0;
            pnlControl.Controls.Add(cmbAlgorithm);

            btnGenerate = new Button { Text = "Згенерувати масив", Location = new Point(520, 20), Width = 150 };
            btnGenerate.Click += BtnGenerate_Click;
            pnlControl.Controls.Add(btnGenerate);

            btnSort = new Button { Text = "Відсортувати", Location = new Point(520, 60), Width = 150 };
            btnSort.Click += BtnSort_Click;
            pnlControl.Controls.Add(btnSort);

            btnCompare = new Button { Text = "Порівняти всі", Location = new Point(520, 100), Width = 150 };
            btnCompare.Click += BtnCompare_Click;
            pnlControl.Controls.Add(btnCompare);

            btnVisualize = new Button { Text = "Оновити графік", Location = new Point(690, 20), Width = 130 };
            btnVisualize.Click += (s, e) => pbChart?.Invalidate();
            pnlControl.Controls.Add(btnVisualize);

            btnSave = new Button { Text = "Зберегти в файл", Location = new Point(690, 60), Width = 130 };
            btnSave.Click += BtnSave_Click;
            pnlControl.Controls.Add(btnSave);

            Label lblManual = new Label
            {
                Text = "Введіть елементи (через пробіл або кому):",
                Location = new Point(20, 140),
                AutoSize = true
            };
            pnlControl.Controls.Add(lblManual);

            txtManualInput = new TextBox
            {
                Location = new Point(20, 165),
                Size = new Size(480, 45),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                Font = new Font("Consolas", 10f)
            };
            pnlControl.Controls.Add(txtManualInput);

            btnLoadManual = new Button
            {
                Text = "Завантажити масив вручну",
                Location = new Point(690, 140),
                Width = 180
            };
            btnLoadManual.Click += BtnLoadManual_Click;
            pnlControl.Controls.Add(btnLoadManual);


            dgvArray = new DataGridView
            {
                Location = new Point(20, 240),
                Size = new Size(500, 300),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };
            this.Controls.Add(dgvArray);


            pbChart = new PictureBox
            {
                Location = new Point(540, 240),
                Size = new Size(620, 300),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };
            pbChart.Paint += pbChart_Paint;
            pbChart.Resize += (s, e) => pbChart.Invalidate();
            this.Controls.Add(pbChart);


            txtResults = new TextBox
            {
                Location = new Point(20, 560),
                Size = new Size(1140, 140),
                Multiline = true,
                ScrollBars = ScrollBars.Vertical,
                ReadOnly = true,
                Font = new Font("Consolas", 10f)
            };
            this.Controls.Add(txtResults);


            lblStatus = new Label
            {
                Text = "Готово",
                Location = new Point(20, 710),
                AutoSize = true,
                ForeColor = Color.Green
            };
            this.Controls.Add(lblStatus);
        }


        /// <summary>
        /// Обробляє натискання кнопки генерації масиву.
        /// </summary>
        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            try
            {
                int n = (int)nudSize.Value;
                int min = int.Parse(txtMin.Text);
                int max = int.Parse(txtMax.Text);

                if (min > max)
                {
                    MessageBox.Show("Мінімальне значення не може бути більшим за максимальне.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string type = cmbType.SelectedItem?.ToString() ?? "Випадковий";

                currentArray = generator.Generate(n, min, max, type);

                UpdateArrayGrid();
                pbChart.Invalidate();

                txtResults.Text = $"Масив згенеровано: {n} елементів, тип: {type}\r\nДіапазон: [{min} … {max}]\r\n";
                lblStatus.Text = "Масив готовий до сортування";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка при генерації:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Помилка генерації";
                lblStatus.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Обробляє натискання кнопки завантаження масиву, введеного вручну.
        /// </summary>
        private void BtnLoadManual_Click(object sender, EventArgs e)
        {
            string input = txtManualInput.Text.Trim();
            if (string.IsNullOrWhiteSpace(input))
            {
                MessageBox.Show("Введіть хоча б одне число.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var separators = new[] { ' ', ',', ';', '\t', '\n', '\r' };
                var parts = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);
                var list = new List<int>();

                foreach (var part in parts)
                {
                    if (int.TryParse(part, out int num))
                        list.Add(num);
                    else
                    {
                        MessageBox.Show($"Некоректне значення: '{part}'", "Помилка формату", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                if (list.Count < 100 || list.Count > 50000)
                {
                    MessageBox.Show("Розмір масиву повинен бути від 100 до 50000 елементів.", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                currentArray = list.ToArray();

                UpdateArrayGrid();
                pbChart.Invalidate();

                txtResults.Text = $"Масив завантажено вручну: {currentArray.Length} елементів\r\n";
                lblStatus.Text = "Масив завантажено вручну";
                lblStatus.ForeColor = Color.DarkBlue;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка обробки введення:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обробляє натискання кнопки запуску сортування вибраним алгоритмом.
        /// </summary>
        private void BtnSort_Click(object sender, EventArgs e)
        {
            if (currentArray == null)
            {
                MessageBox.Show("Спочатку згенеруйте або завантажте масив.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string selected = cmbAlgorithm.SelectedItem?.ToString() ?? "";

                if (string.IsNullOrEmpty(selected))
                {
                    MessageBox.Show("Оберіть алгоритм.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }


                SortingAlgorithm sorter = GetSorter(selected);
                SortResult result = sorter.Sort((int[])currentArray.Clone());

                currentArray = result.SortedArray;

                UpdateArrayGrid();
                pbChart.Invalidate();

                txtResults.Text = result.GetFullReport();
                lblStatus.Text = "Сортування завершено";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка під час сортування:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Помилка сортування";
                lblStatus.ForeColor = Color.Red;
            }
        }

        /// <summary>
        /// Обробляє натискання кнопки порівняння всіх доступних алгоритмів сортування.
        /// </summary>
        private void BtnCompare_Click(object sender, EventArgs e)
        {
            if (currentArray == null)
            {
                MessageBox.Show("Спочатку згенеруйте або завантажте масив.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                PerformanceComparer comparer = new PerformanceComparer();
                string report = comparer.CompareAll((int[])currentArray.Clone());
                txtResults.Text = report;
                lblStatus.Text = "Порівняння завершено";
                lblStatus.ForeColor = Color.Green;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Помилка порівняння:\n{ex.Message}", "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Обробляє натискання кнопки збереження результатів у файл.
        /// </summary>
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (currentArray == null)
            {
                MessageBox.Show("Немає даних для збереження.", "Попередження", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Текстові файли (*.txt)|*.txt|Усі файли (*.*)|*.*",
                DefaultExt = "txt",
                FileName = $"sort_result_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            })
            {
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    FileSaver.Save(sfd.FileName, currentArray, txtResults.Text);
                    MessageBox.Show("Результати успішно збережено.", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }


        /// <summary>
        /// Оновлює дані в таблиці DataGridView, відображаючи перші 1000 елементів.
        /// </summary>
        private void UpdateArrayGrid()
        {
            dgvArray.Rows.Clear();
            dgvArray.Columns.Clear();

            dgvArray.Columns.Add("Index", "Індекс");
            dgvArray.Columns.Add("Value", "Значення");

            int limit = Math.Min(currentArray.Length, 1000);

            for (int i = 0; i < limit; i++)
            {
                dgvArray.Rows.Add(i, currentArray[i]);
            }

            if (currentArray.Length > 1000)
            {
                dgvArray.Rows.Add("...", "... (всього " + currentArray.Length + " елементів)");
            }
        }

        /// <summary>
        /// Виконує малювання графіка значень масиву за допомогою GDI+.
        /// </summary>
        private void pbChart_Paint(object sender, PaintEventArgs e)
        {
            if (currentArray == null || currentArray.Length == 0)
                return;

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int w = pbChart.Width;
            int h = pbChart.Height;

            int marginLeft = 50;
            int marginRight = 20;
            int marginTop = 20;
            int marginBottom = 50;

            int plotWidth = w - marginLeft - marginRight;
            int plotHeight = h - marginTop - marginBottom;

            if (plotWidth < 20 || plotHeight < 20)
                return;

            int minVal = int.MaxValue;
            int maxVal = int.MinValue;
            foreach (int val in currentArray)
            {
                if (val < minVal) minVal = val;
                if (val > maxVal) maxVal = val;
            }
            if (maxVal == minVal) maxVal += 1;

            float yScale = (float)plotHeight / (maxVal - minVal);

            const int MIN_BAR_WIDTH = 2;
            int maxBars = plotWidth / MIN_BAR_WIDTH;
            int step = currentArray.Length <= maxBars ? 1 : (int)Math.Ceiling((double)currentArray.Length / maxBars);

            float barWidth = (float)plotWidth / ((currentArray.Length + step - 1) / step + 1);

            using (Pen axisPen = new Pen(Color.FromArgb(140, 140, 140), 1f))
            using (SolidBrush barBrush = new SolidBrush(Color.SteelBlue))
            using (SolidBrush textBrush = new SolidBrush(Color.Black))
            using (Font font = new Font("Segoe UI", 9f))
            {
                g.DrawLine(axisPen, marginLeft, marginTop + plotHeight, marginLeft + plotWidth, marginTop + plotHeight);
                g.DrawLine(axisPen, marginLeft, marginTop, marginLeft, marginTop + plotHeight);

                for (int i = 0; i <= 5; i++)
                {
                    int val = minVal + (maxVal - minVal) * i / 5;
                    float yPos = marginTop + plotHeight - (val - minVal) * yScale;

                    g.DrawLine(axisPen, marginLeft - 6, yPos, marginLeft, yPos);

                    string label = val.ToString("N0");
                    SizeF sz = g.MeasureString(label, font);
                    g.DrawString(label, font, textBrush, marginLeft - sz.Width - 8, yPos - sz.Height / 2);
                }

                g.DrawString("0", font, textBrush, marginLeft - 10, marginTop + plotHeight + 8);
                g.DrawString(currentArray.Length.ToString(), font, textBrush,
                             marginLeft + plotWidth - 40, marginTop + plotHeight + 8);

                for (int i = 0; i < currentArray.Length; i += step)
                {
                    int val = currentArray[i];
                    float barHeight = (val - minVal) * yScale;

                    float x = marginLeft + (i / (float)step) * barWidth;
                    float y = marginTop + plotHeight - barHeight;

                    g.FillRectangle(barBrush, x, y, barWidth * 0.85f, barHeight);
                }
            }
        }

        /// <summary>
        /// Повертає об'єкт відповідного алгоритму сортування на основі його назви.
        /// </summary>
        /// <param name="name">Назва алгоритму, обрана в ComboBox.</param>
        /// <returns>Екземпляр класу, що наслідує <see cref="SortingAlgorithm"/>.</returns>
        private SortingAlgorithm GetSorter(string name)
        {
            if (name.Contains("Quick")) return new QuickSort();
            if (name.Contains("Heap")) return new HeapSort();
            if (name.Contains("Smooth")) return new SmoothSort();
            if (name.Contains("Intro")) return new IntroSort();
            return new QuickSort();
        }
    }
}