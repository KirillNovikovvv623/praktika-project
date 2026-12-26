using System.Text;
using KvalitetStroy.Core;
using KvalitetStroy.Data;
using KvalitetStroy.Exchange;

namespace KvalitetStroy.UI;

public class MainForm : Form
{
    private readonly UserAccount _currentUser;
    private readonly ObjectRepository _repository;
    private readonly DictionaryCacheService _cache;
    private readonly EstimateCalculator _calculator = new();
    private readonly CsvExchangeService _exchange = new();

    private DataGridView _gridObjects = null!;
    private TextBox _txtCipher = null!;
    private TextBox _txtObjName = null!;
    private TextBox _txtAddress = null!;
    private ComboBox _cmbStage = null!;

    private ComboBox _cmbSelectObject = null!;
    private DataGridView _gridStatement = null!;
    private Label _lblGrandTotal = null!;
    private TextBox _txtWorkCode = null!;
    private TextBox _txtWorkName = null!;
    private TextBox _txtUnit = null!;
    private NumericUpDown _numVolume = null!;
    private NumericUpDown _numPrice = null!;
    private ComboBox _cmbCoeff = null!;

    public MainForm(UserAccount currentUser, ObjectRepository repository, DictionaryCacheService cache)
    {
        _currentUser = currentUser;
        _repository = repository;
        _cache = cache;

        Text = $"АИС учета строительной документации ООО «Квалитет-Строй» (v.1.2.0) — {_currentUser.FullName} [{_currentUser.RoleDisplayName}]";
        Size = new Size(1120, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 9.5f);

        InitializeLayout();
        RefreshObjectsData();
    }

    private void InitializeLayout()
    {
        var topPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 44,
            BackColor = Color.FromArgb(240, 244, 249),
            Padding = new Padding(12, 10, 12, 8)
        };

        var lblUser = new Label
        {
            Text = $"Пользователь: {_currentUser.FullName}   |   Роль: {_currentUser.RoleDisplayName}   |   Сборка: v.1.2.0",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(25, 55, 95)
        };
        topPanel.Controls.Add(lblUser);

        var tabs = new TabControl { Dock = DockStyle.Fill };

        var tabObjects = new TabPage("Карточки строительных объектов");
        BuildObjectsTab(tabObjects);

        var tabStatements = new TabPage("Сметные ведомости и импорт/экспорт (CSV / XLSX)");
        BuildStatementsTab(tabStatements);

        tabs.TabPages.Add(tabObjects);
        tabs.TabPages.Add(tabStatements);

        Controls.Add(tabs);
        Controls.Add(topPanel);
    }

    private void BuildObjectsTab(TabPage page)
    {
        _gridObjects = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect,
            BackgroundColor = Color.White
        };

        var addPanel = new GroupBox
        {
            Text = "Добавление новой карточки строительного объекта",
            Dock = DockStyle.Bottom,
            Height = 145,
            Padding = new Padding(12)
        };

        var lblCipher = new Label { Text = "Шифр объекта:", Location = new Point(15, 28), AutoSize = true };
        _txtCipher = new TextBox { Location = new Point(15, 50), Width = 140, PlaceholderText = "КС-2026-04" };

        var lblName = new Label { Text = "Наименование объекта:", Location = new Point(170, 28), AutoSize = true };
        _txtObjName = new TextBox { Location = new Point(170, 50), Width = 310, PlaceholderText = "Жилой дом № 5" };

        var lblAddr = new Label { Text = "Строительный адрес:", Location = new Point(495, 28), AutoSize = true };
        _txtAddress = new TextBox { Location = new Point(495, 50), Width = 330, PlaceholderText = "г. Ижевск, ул. Ленина, д. 45" };

        var lblStage = new Label { Text = "Текущий этап работ:", Location = new Point(840, 28), AutoSize = true };
        _cmbStage = new ComboBox { Location = new Point(840, 50), Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbStage.Items.AddRange(new object[] { "Подготовительные работы", "Устройство фундамента", "Монтаж каркаса", "Отделочные работы", "Сдача объекта" });
        _cmbStage.SelectedIndex = 0;

        var btnAddObject = new Button
        {
            Text = "Сохранить карточку объекта",
            Location = new Point(15, 92),
            Size = new Size(230, 34),
            BackColor = Color.FromArgb(30, 120, 70),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAddObject.Click += OnAddObjectClick;

        addPanel.Controls.AddRange(new Control[]
        {
            lblCipher, _txtCipher, lblName, _txtObjName, lblAddr, _txtAddress, lblStage, _cmbStage, btnAddObject
        });

        page.Controls.Add(_gridObjects);
        page.Controls.Add(addPanel);
    }

    private void BuildStatementsTab(TabPage page)
    {
        var toolbar = new Panel { Dock = DockStyle.Top, Height = 52, Padding = new Padding(10) };

        var lblObj = new Label { Text = "Строительный объект:", Location = new Point(12, 16), AutoSize = true };
        _cmbSelectObject = new ComboBox { Location = new Point(165, 13), Width = 360, DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbSelectObject.SelectedIndexChanged += (_, _) => RefreshStatementGrid();

        var btnImportCsv = new Button { Text = "Импорт из CSV...", Location = new Point(545, 11), Size = new Size(165, 32) };
        btnImportCsv.Click += OnImportCsvClick;

        var btnExportCsv = new Button { Text = "Экспорт в CSV", Location = new Point(720, 11), Size = new Size(165, 32) };
        btnExportCsv.Click += OnExportCsvClick;

        var btnExportXlsx = new Button
        {
            Text = "Экспорт в XLSX (Excel)",
            Location = new Point(895, 11),
            Size = new Size(185, 32),
            BackColor = Color.FromArgb(30, 90, 160),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnExportXlsx.Click += OnExportXlsxClick;

        toolbar.Controls.AddRange(new Control[] { lblObj, _cmbSelectObject, btnImportCsv, btnExportCsv, btnExportXlsx });

        _gridStatement = new DataGridView
        {
            Dock = DockStyle.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            BackgroundColor = Color.White
        };

        var bottomPanel = new GroupBox
        {
            Text = "Добавление позиции в сметную ведомость (с автоматическим расчетом стоимости)",
            Dock = DockStyle.Bottom,
            Height = 140,
            Padding = new Padding(10)
        };

        bottomPanel.Controls.Add(new Label { Text = "Шифр ГЭСН:", Location = new Point(15, 26), AutoSize = true });
        _txtWorkCode = new TextBox { Location = new Point(15, 48), Width = 110, Text = "ГЭСН-11-01" };

        bottomPanel.Controls.Add(new Label { Text = "Наименование работ:", Location = new Point(135, 26), AutoSize = true });
        _txtWorkName = new TextBox { Location = new Point(135, 48), Width = 320, Text = "Устройство цементно-песчаной стяжки" };

        bottomPanel.Controls.Add(new Label { Text = "Ед. изм.:", Location = new Point(465, 26), AutoSize = true });
        _txtUnit = new TextBox { Location = new Point(465, 48), Width = 65, Text = "м2" };

        bottomPanel.Controls.Add(new Label { Text = "Объем:", Location = new Point(540, 26), AutoSize = true });
        _numVolume = new NumericUpDown { Location = new Point(540, 48), Width = 95, DecimalPlaces = 2, Maximum = 1000000, Value = 150 };

        bottomPanel.Controls.Add(new Label { Text = "Базовая цена:", Location = new Point(645, 26), AutoSize = true });
        _numPrice = new NumericUpDown { Location = new Point(645, 48), Width = 115, DecimalPlaces = 2, Maximum = 10000000, Value = 480 };

        bottomPanel.Controls.Add(new Label { Text = "Коэффициент:", Location = new Point(770, 26), AutoSize = true });
        _cmbCoeff = new ComboBox { Location = new Point(770, 48), Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
        foreach (var kv in _cache.GetAll())
            _cmbCoeff.Items.Add($"{kv.Key} ({kv.Value})");
        _cmbCoeff.SelectedIndex = 0;

        var btnAddItem = new Button
        {
            Text = "Добавить",
            Location = new Point(940, 46),
            Size = new Size(135, 30),
            BackColor = Color.FromArgb(30, 120, 70),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };
        btnAddItem.Click += OnAddEstimateItemClick;

        _lblGrandTotal = new Label
        {
            Text = "ИТОГО по ведомости: 0,00 руб.",
            Location = new Point(15, 95),
            AutoSize = true,
            Font = new Font("Segoe UI", 10.5f, FontStyle.Bold),
            ForeColor = Color.FromArgb(20, 70, 130)
        };

        bottomPanel.Controls.AddRange(new Control[]
        {
            _txtWorkCode, _txtWorkName, _txtUnit, _numVolume, _numPrice, _cmbCoeff, btnAddItem, _lblGrandTotal
        });

        page.Controls.Add(_gridStatement);
        page.Controls.Add(toolbar);
        page.Controls.Add(bottomPanel);
    }

    private void RefreshObjectsData()
    {
        var objects = _repository.GetAllObjects().ToList();
        _gridObjects.DataSource = null;
        _gridObjects.DataSource = objects.Select(o => new
        {
            ИД = o.Id,
            Шифр = o.Cipher,
            Наименование = o.Name,
            Адрес = o.Address,
            Этап = o.Stage,
            Статус = o.Status
        }).ToList();

        int prevIndex = _cmbSelectObject.SelectedIndex;
        _cmbSelectObject.Items.Clear();
        foreach (var obj in objects)
            _cmbSelectObject.Items.Add(obj);

        if (_cmbSelectObject.Items.Count > 0)
            _cmbSelectObject.SelectedIndex = prevIndex >= 0 && prevIndex < _cmbSelectObject.Items.Count ? prevIndex : 0;
    }

    private void RefreshStatementGrid()
    {
        if (_cmbSelectObject.SelectedItem is not ConstructionObject selectedObj)
            return;

        var items = _repository.GetItemsByObject(selectedObj.Id);
        _gridStatement.DataSource = null;
        _gridStatement.DataSource = items.Select(i => new
        {
            Шифр = i.WorkCode,
            Наименование_работ = i.WorkName,
            Ед_изм = i.Unit,
            Объем = i.Volume,
            Базовая_цена = i.BasePrice,
            Коэффициент = i.Coefficient,
            Итоговая_стоимость = i.TotalCost
        }).ToList();

        decimal total = items.Sum(i => i.TotalCost);
        _lblGrandTotal.Text = $"ИТОГО по ведомости объекта [{selectedObj.Cipher}]: {total:N2} руб.";
    }

    private void OnAddObjectClick(object? sender, EventArgs e)
    {
        var newObj = new ConstructionObject
        {
            Cipher = _txtCipher.Text.Trim(),
            Name = _txtObjName.Text.Trim(),
            Address = _txtAddress.Text.Trim(),
            Stage = _cmbStage.SelectedItem?.ToString() ?? "Подготовительные работы"
        };

        if (!_calculator.ValidateConstructionObject(newObj, out var errors))
        {
            MessageBox.Show(string.Join("\n", errors), "Ошибка валидации реквизитов", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _repository.SaveObject(newObj);
            _txtCipher.Clear();
            _txtObjName.Clear();
            _txtAddress.Clear();
            RefreshObjectsData();
            MessageBox.Show($"Карточка объекта [{newObj.Cipher}] успешно сохранена.", "Сохранено", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка сохранения", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnAddEstimateItemClick(object? sender, EventArgs e)
    {
        if (_cmbSelectObject.SelectedItem is not ConstructionObject selectedObj)
            return;

        if (string.IsNullOrWhiteSpace(_txtWorkCode.Text) || string.IsNullOrWhiteSpace(_txtWorkName.Text))
        {
            MessageBox.Show("Заполните шифр и наименование строительных работ.", "Проверка данных", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        string selectedCoeffText = _cmbCoeff.SelectedItem?.ToString() ?? "REG_UDM (1.15)";
        string coeffKey = selectedCoeffText.Split(' ')[0];
        decimal coeffVal = _cache.GetCoefficient(coeffKey);

        decimal cost = _calculator.CalculateItemCost(_numVolume.Value, _numPrice.Value, coeffVal);

        _repository.AddEstimateItem(new EstimateItem
        {
            ObjectId = selectedObj.Id,
            WorkCode = _txtWorkCode.Text.Trim(),
            WorkName = _txtWorkName.Text.Trim(),
            Unit = _txtUnit.Text.Trim(),
            Volume = _numVolume.Value,
            BasePrice = _numPrice.Value,
            Coefficient = coeffVal,
            TotalCost = cost
        });

        RefreshStatementGrid();
    }

    private void OnImportCsvClick(object? sender, EventArgs e)
    {
        if (_cmbSelectObject.SelectedItem is not ConstructionObject selectedObj)
            return;

        using var ofd = new OpenFileDialog { Filter = "CSV файлы (*.csv)|*.csv|Все файлы (*.*)|*.*" };
        if (ofd.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            string content = File.ReadAllText(ofd.FileName, Encoding.UTF8);
            var imported = _exchange.ImportFromCsv(content);
            _repository.SaveEstimateItems(selectedObj.Id, imported);
            RefreshStatementGrid();
            MessageBox.Show($"Успешно импортировано позиций: {imported.Count}", "Импорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка импорта файла:\n{ex.Message}", "Ошибка формата CSV", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void OnExportCsvClick(object? sender, EventArgs e)
    {
        if (_cmbSelectObject.SelectedItem is not ConstructionObject selectedObj)
            return;

        using var sfd = new SaveFileDialog
        {
            Filter = "CSV файлы (*.csv)|*.csv",
            FileName = $"Ведомость_{selectedObj.Cipher}.csv"
        };
        if (sfd.ShowDialog() != DialogResult.OK)
            return;

        var statement = new ConstructionStatement
        {
            ObjectCipher = selectedObj.Cipher,
            ObjectName = selectedObj.Name,
            Items = _repository.GetItemsByObject(selectedObj.Id)
        };

        File.WriteAllText(sfd.FileName, _exchange.ExportStatementToCsv(statement), new UTF8Encoding(true));
        MessageBox.Show("Ведомость успешно экспортирована в формат CSV.", "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void OnExportXlsxClick(object? sender, EventArgs e)
    {
        if (_cmbSelectObject.SelectedItem is not ConstructionObject selectedObj)
            return;

        using var sfd = new SaveFileDialog
        {
            Filter = "Excel файлы (*.xlsx)|*.xlsx",
            FileName = $"Ведомость_{selectedObj.Cipher}.xlsx"
        };
        if (sfd.ShowDialog() != DialogResult.OK)
            return;

        var statement = new ConstructionStatement
        {
            ObjectCipher = selectedObj.Cipher,
            ObjectName = selectedObj.Name,
            Items = _repository.GetItemsByObject(selectedObj.Id)
        };

        _exchange.ExportStatementToXlsx(statement, sfd.FileName);
        MessageBox.Show("Ведомость успешно сформирована и сохранена в формат Excel (.xlsx).", "Экспорт завершен", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
