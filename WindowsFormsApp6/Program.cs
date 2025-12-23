using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows.Forms;

namespace ScooterRentalApp
{
    // 1. Перечисление типов самокатов
    public enum ScooterType
    {
        Electric,
        Mechanical,
        Kids,
        Sport
    }

    // 2. Класс самоката
    public class Scooter
    {
        public string Model { get; set; }
        public int BatteryCharge { get; set; }
        public ScooterType Type { get; set; }
        public int Quantity { get; set; }

        public Scooter() { }

        public Scooter(string model, int batteryCharge, ScooterType type, int quantity = 1)
        {
            Model = model;

            // Простая проверка границ
            if (batteryCharge < 0)
                BatteryCharge = 0;
            else if (batteryCharge > 100)
                BatteryCharge = 100;
            else
                BatteryCharge = batteryCharge;

            Type = type;
            Quantity = quantity;
        }

        public void Upgrade()
        {
            if (BatteryCharge == 50)
                BatteryCharge = 75;
            else if (BatteryCharge == 75)
                BatteryCharge = 100;
            else if (BatteryCharge == 100)
                BatteryCharge = 100;
        }

        public override string ToString()
        {
            return $"{Model} ({Type}), Заряд: {BatteryCharge}%, Количество: {Quantity}";
        }
    }

    // 3. Класс пункта проката
    public class RentalPoint
    {
        public string Name { get; set; }
        public List<Scooter> Scooters { get; set; }

        public RentalPoint()
        {
            Scooters = new List<Scooter>();
        }

        public RentalPoint(string name) : this()
        {
            Name = name;
        }

        public void AddScooter(Scooter scooter)
        {
            var existingScooter = Scooters.FirstOrDefault(s =>
                s.Model == scooter.Model &&
                s.Type == scooter.Type &&
                s.BatteryCharge == scooter.BatteryCharge);

            if (existingScooter != null)
            {
                existingScooter.Quantity += scooter.Quantity;
            }
            else
            {
                Scooters.Add(scooter);
            }
        }

        public int TotalScootersCount => Scooters.Sum(s => s.Quantity);

        public override string ToString()
        {
            return $"{Name} (Всего самокатов: {TotalScootersCount})";
        }
    }

    // 4. Менеджер данных
    public static class DataManager
    {
        private const string DataFileName = "rental_data.json";

        public static List<RentalPoint> LoadData()
        {
            if (!File.Exists(DataFileName))
                return GetDefaultData();

            try
            {
                string json = File.ReadAllText(DataFileName);
                return JsonSerializer.Deserialize<List<RentalPoint>>(json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch
            {
                return GetDefaultData();
            }
        }

        public static void SaveData(List<RentalPoint> rentalPoints)
        {
            try
            {
                string json = JsonSerializer.Serialize(rentalPoints,
                    new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(DataFileName, json);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении данных: {ex.Message}", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static List<RentalPoint> GetDefaultData()
        {
            var points = new List<RentalPoint>
            {
                new RentalPoint("Центральный парк")
            };

            points[0].AddScooter(new Scooter("Xiaomi Pro", 75, ScooterType.Electric, 5));
            points[0].AddScooter(new Scooter("Razor A5", 100, ScooterType.Mechanical, 3));

            var point2 = new RentalPoint("Набережная");
            point2.AddScooter(new Scooter("Ninebot Max", 50, ScooterType.Electric, 4));
            point2.AddScooter(new Scooter("Micro Sprite", 75, ScooterType.Kids, 2));
            points.Add(point2);

            return points;
        }
    }

    // 5. Диалог ввода
    public class InputDialog : Form
    {
        public string Value => txtInput.Text;
        private TextBox txtInput;
        private Label lblPrompt;

        public InputDialog(string prompt, string title)
        {
            InitializeDialog(prompt, title);
        }

        private void InitializeDialog(string prompt, string title)
        {
            lblPrompt = new Label();
            txtInput = new TextBox();
            var btnOk = new Button();
            var btnCancel = new Button();

            lblPrompt.Location = new Point(12, 20);
            lblPrompt.Size = new Size(300, 20);
            lblPrompt.Text = prompt;
            lblPrompt.TextAlign = ContentAlignment.MiddleLeft;

            txtInput.Location = new Point(12, 50);
            txtInput.Size = new Size(300, 20);

            btnOk.Text = "OK";
            btnOk.DialogResult = DialogResult.OK;
            btnOk.Location = new Point(156, 80);
            btnOk.Size = new Size(75, 23);

            btnCancel.Text = "Отмена";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Location = new Point(237, 80);
            btnCancel.Size = new Size(75, 23);

            ClientSize = new Size(324, 115);
            Controls.AddRange(new Control[] { lblPrompt, txtInput, btnOk, btnCancel });
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = title;
        }
    }

    // 6. Форма добавления самоката
    public class AddScooterForm : Form
    {
        public Scooter Scooter { get; private set; }
        private ComboBox cmbType;
        private TextBox txtModel;
        private NumericUpDown numCharge;
        private NumericUpDown numQuantity;

        public AddScooterForm()
        {
            InitializeForm();
        }

        private void InitializeForm()
        {
            var lblModel = new Label { Text = "Модель:", Location = new Point(12, 15), Size = new Size(100, 20) };
            txtModel = new TextBox { Location = new Point(120, 12), Size = new Size(150, 20) };

            var lblCharge = new Label { Text = "Заряд (%):", Location = new Point(12, 45), Size = new Size(100, 20) };
            numCharge = new NumericUpDown
            {
                Location = new Point(120, 42),
                Size = new Size(60, 20),
                Minimum = 0,
                Maximum = 100,
                Value = 50
            };

            var lblType = new Label { Text = "Тип:", Location = new Point(12, 75), Size = new Size(100, 20) };
            cmbType = new ComboBox
            {
                Location = new Point(120, 72),
                Size = new Size(150, 21),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbType.DataSource = Enum.GetValues(typeof(ScooterType));

            var lblQuantity = new Label { Text = "Количество:", Location = new Point(12, 105), Size = new Size(100, 20) };
            numQuantity = new NumericUpDown
            {
                Location = new Point(120, 102),
                Size = new Size(60, 20),
                Minimum = 1,
                Maximum = 100,
                Value = 1
            };

            var btnOk = new Button
            {
                Text = "Добавить",
                DialogResult = DialogResult.OK,
                Location = new Point(116, 140),
                Size = new Size(75, 23)
            };

            var btnCancel = new Button
            {
                Text = "Отмена",
                DialogResult = DialogResult.Cancel,
                Location = new Point(197, 140),
                Size = new Size(75, 23)
            };

            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtModel.Text))
                {
                    MessageBox.Show("Введите модель самоката!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    DialogResult = DialogResult.None;
                    return;
                }

                Scooter = new Scooter(
                    txtModel.Text,
                    (int)numCharge.Value,
                    (ScooterType)cmbType.SelectedItem,
                    (int)numQuantity.Value
                );
            };

            ClientSize = new Size(282, 175);
            Controls.AddRange(new Control[]
            {
                lblModel, txtModel,
                lblCharge, numCharge,
                lblType, cmbType,
                lblQuantity, numQuantity,
                btnOk, btnCancel
            });
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            AcceptButton = btnOk;
            CancelButton = btnCancel;
            Text = "Добавить самокат";
        }
    }

    // 7. ГЛАВНАЯ ФОРМА
    public class MainForm : Form
    {
        private List<RentalPoint> rentalPoints;
        private BindingSource rentalPointsBindingSource;
        private BindingSource scootersBindingSource;

        private DataGridView dgvRentalPoints;
        private DataGridView dgvScooters;
        private Label lblScootersCount;
        private Button btnAddRentalPoint;
        private Button btnAddScooter;
        private SplitContainer splitContainer1;

        public MainForm()
        {
            InitializeComponent();
            InitializeData();
            InitializeDataGridViews();
            SetupToolbar();
        }

        private void InitializeComponent()
        {
            // Основные настройки формы
            this.Text = "Пункт проката самокатов";
            this.Size = new Size(900, 500);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Создаем контролы
            dgvRentalPoints = new DataGridView();
            dgvScooters = new DataGridView();
            lblScootersCount = new Label();
            btnAddRentalPoint = new Button();
            btnAddScooter = new Button();
            splitContainer1 = new SplitContainer();

            // Настройка SplitContainer
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 30);
            splitContainer1.Size = new Size(900, 470);
            splitContainer1.SplitterDistance = 350;

            // Левая панель - Пункты проката
            var leftPanel = new Panel();
            leftPanel.Dock = DockStyle.Fill;
            leftPanel.Padding = new Padding(10);

            btnAddRentalPoint.Text = "Добавить пункт проката";
            btnAddRentalPoint.Location = new Point(10, 10);
            btnAddRentalPoint.Size = new Size(150, 30);
            btnAddRentalPoint.Click += btnAddRentalPoint_Click;

            dgvRentalPoints.Location = new Point(10, 50);
            dgvRentalPoints.Size = new Size(320, 390);
            dgvRentalPoints.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                    AnchorStyles.Left | AnchorStyles.Right;
            dgvRentalPoints.SelectionChanged += dgvRentalPoints_SelectionChanged;

            leftPanel.Controls.Add(btnAddRentalPoint);
            leftPanel.Controls.Add(dgvRentalPoints);
            splitContainer1.Panel1.Controls.Add(leftPanel);

            // Правая панель - Самокаты
            var rightPanel = new Panel();
            rightPanel.Dock = DockStyle.Fill;
            rightPanel.Padding = new Padding(10);

            lblScootersCount.Text = "Самокаты в пункте:";
            lblScootersCount.Location = new Point(10, 15);
            lblScootersCount.Size = new Size(300, 20);
            lblScootersCount.Font = new Font(lblScootersCount.Font, FontStyle.Bold);

            btnAddScooter.Text = "Добавить самокат";
            btnAddScooter.Location = new Point(400, 10);
            btnAddScooter.Size = new Size(150, 30);
            btnAddScooter.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnAddScooter.Click += btnAddScooter_Click;

            dgvScooters.Location = new Point(10, 50);
            dgvScooters.Size = new Size(540, 390);
            dgvScooters.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                AnchorStyles.Left | AnchorStyles.Right;

            rightPanel.Controls.Add(lblScootersCount);
            rightPanel.Controls.Add(btnAddScooter);
            rightPanel.Controls.Add(dgvScooters);
            splitContainer1.Panel2.Controls.Add(rightPanel);

            // Добавляем SplitContainer на форму
            this.Controls.Add(splitContainer1);
        }

        private void InitializeData()
        {
            rentalPoints = DataManager.LoadData();
            rentalPointsBindingSource = new BindingSource { DataSource = rentalPoints };
            scootersBindingSource = new BindingSource();
        }

        private void InitializeDataGridViews()
        {
            // Настройка DataGridView для пунктов проката
            dgvRentalPoints.AutoGenerateColumns = false;
            dgvRentalPoints.DataSource = rentalPointsBindingSource;

            // Очищаем колонки и добавляем свои
            dgvRentalPoints.Columns.Clear();
            dgvRentalPoints.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Название пункта",
                DataPropertyName = "Name",
                Width = 200
            });

            dgvRentalPoints.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Количество самокатов",
                DataPropertyName = "TotalScootersCount",
                Width = 150
            });

            // Настройка DataGridView для самокатов
            dgvScooters.AutoGenerateColumns = false;
            dgvScooters.DataSource = scootersBindingSource;

            dgvScooters.Columns.Clear();
            var columns = new[]
            {
                new DataGridViewTextBoxColumn {
                    HeaderText = "Модель",
                    DataPropertyName = "Model",
                    Width = 150
                },
                new DataGridViewTextBoxColumn {
                    HeaderText = "Заряд (%)",
                    DataPropertyName = "BatteryCharge",
                    Width = 80
                },
                new DataGridViewTextBoxColumn {
                    HeaderText = "Тип",
                    DataPropertyName = "Type",
                    Width = 100
                },
                new DataGridViewTextBoxColumn {
                    HeaderText = "Количество",
                    DataPropertyName = "Quantity",
                    Width = 80
                }
            };

            foreach (var column in columns)
                dgvScooters.Columns.Add(column);
        }

        private void SetupToolbar()
        {
            var toolStrip = new ToolStrip();

            // Кнопка сохранения
            var saveButton = new ToolStripButton("Сохранить данные", null, (s, e) => SaveData());
            toolStrip.Items.Add(saveButton);

            toolStrip.Items.Add(new ToolStripSeparator());

            // Кнопки запросов LINQ
            var queriesLabel = new ToolStripLabel("Запросы LINQ:");
            toolStrip.Items.Add(queriesLabel);

            var query1Button = new ToolStripButton("Самокаты по заряду", null,
                (s, e) => ShowScootersByBattery());
            toolStrip.Items.Add(query1Button);

            var query2Button = new ToolStripButton("Пункты по количеству", null,
                (s, e) => ShowPointsByTotalCount());
            toolStrip.Items.Add(query2Button);

            var query3Button = new ToolStripButton("Самокаты по типам", null,
                (s, e) => ShowScootersByType());
            toolStrip.Items.Add(query3Button);

            this.Controls.Add(toolStrip);
            toolStrip.Dock = DockStyle.Top;
        }

        private void SaveData()
        {
            DataManager.SaveData(rentalPoints);
            MessageBox.Show("Данные успешно сохранены в файл rental_data.json",
                "Сохранение", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // 6.1 Запрос: Список самокатов с указанным зарядом батареи
        private void ShowScootersByBattery()
        {
            using (var dialog = new InputDialog("Введите заряд батареи (0-100):", "Запрос по заряду"))
            {
                if (dialog.ShowDialog() == DialogResult.OK &&
                    int.TryParse(dialog.Value, out int charge) &&
                    charge >= 0 && charge <= 100)
                {
                    var result = rentalPoints
                        .SelectMany(rp => rp.Scooters.Select(s => new
                        {
                            Пункт = rp.Name,
                            Модель = s.Model,
                            Тип = s.Type.ToString(),
                            Заряд = s.BatteryCharge,
                            Количество = s.Quantity
                        }))
                        .Where(x => x.Заряд == charge)
                        .ToList();

                    if (result.Count == 0)
                    {
                        MessageBox.Show($"Самокатов с зарядом {charge}% не найдено",
                            "Результат", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        ShowResults($"Самокаты с зарядом {charge}%", result);
                    }
                }
            }
        }

        // 6.2 Запрос: Пункты проката, отсортированные по общему количеству самокатов
        private void ShowPointsByTotalCount()
        {
            var result = rentalPoints
                .Select(rp => new
                {
                    Пункт = rp.Name,
                    КоличествоСамокатов = rp.TotalScootersCount,
                    ТипыСамокатов = string.Join(", ",
                        rp.Scooters.GroupBy(s => s.Type)
                                  .Select(g => $"{g.Key}: {g.Sum(s => s.Quantity)}шт"))
                })
                .OrderByDescending(x => x.КоличествоСамокатов)
                .ToList();

            ShowResults("Пункты проката по количеству самокатов", result);
        }

        // 6.3 Запрос: Количество самокатов по типам
        private void ShowScootersByType()
        {
            if (dgvRentalPoints.SelectedRows.Count == 0)
            {
                using (var dialog = new InputDialog("Введите название пункта проката:", "Запрос по типам"))
                {
                    if (dialog.ShowDialog() == DialogResult.OK)
                    {
                        ExecuteTypeQuery(dialog.Value);
                    }
                }
            }
            else
            {
                var selectedPoint = dgvRentalPoints.SelectedRows[0].DataBoundItem as RentalPoint;
                ExecuteTypeQuery(selectedPoint.Name);
            }
        }

        private void ExecuteTypeQuery(string pointName)
        {
            var rentalPoint = rentalPoints.FirstOrDefault(rp =>
                rp.Name.Equals(pointName, StringComparison.OrdinalIgnoreCase));

            if (rentalPoint != null)
            {
                var result = rentalPoint.Scooters
                    .GroupBy(s => s.Type)
                    .Select(g => new
                    {
                        Тип = g.Key.ToString(),
                        Количество = g.Sum(s => s.Quantity),
                        Модели = string.Join(", ", g.Select(s => s.Model).Distinct())
                    })
                    .ToList();

                ShowResults($"Типы самокатов в пункте '{pointName}'", result);
            }
            else
            {
                MessageBox.Show($"Пункт проката '{pointName}' не найден.",
                    "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ShowResults<T>(string title, List<T> data)
        {
            var form = new Form
            {
                Text = title,
                Size = new Size(600, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false
            };

            var dgv = new DataGridView
            {
                Dock = DockStyle.Fill,
                AutoGenerateColumns = true,
                DataSource = data,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AllowUserToOrderColumns = false
            };

            form.Controls.Add(dgv);
            form.ShowDialog();
        }

        private void dgvRentalPoints_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvRentalPoints.SelectedRows.Count > 0)
            {
                var selectedPoint = dgvRentalPoints.SelectedRows[0].DataBoundItem as RentalPoint;
                if (selectedPoint != null)
                {
                    scootersBindingSource.DataSource = selectedPoint.Scooters;
                    lblScootersCount.Text = $"Самокаты в пункте: {selectedPoint.Name} (всего: {selectedPoint.TotalScootersCount})";
                }
            }
        }

        private void btnAddRentalPoint_Click(object sender, EventArgs e)
        {
            using (var dialog = new InputDialog("Введите название нового пункта проката:", "Добавление пункта"))
            {
                if (dialog.ShowDialog() == DialogResult.OK && !string.IsNullOrWhiteSpace(dialog.Value))
                {
                    rentalPoints.Add(new RentalPoint(dialog.Value.Trim()));
                    rentalPointsBindingSource.ResetBindings(false);
                }
            }
        }

        private void btnAddScooter_Click(object sender, EventArgs e)
        {
            if (dgvRentalPoints.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите пункт проката в левой таблице!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var addForm = new AddScooterForm();
            if (addForm.ShowDialog() == DialogResult.OK)
            {
                var selectedPoint = dgvRentalPoints.SelectedRows[0].DataBoundItem as RentalPoint;
                selectedPoint.AddScooter(addForm.Scooter);
                scootersBindingSource.ResetBindings(false);
                rentalPointsBindingSource.ResetBindings(false);
            }
        }
    }

    // 8. Точка входа
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}