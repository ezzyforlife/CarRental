namespace CarRental;

partial class MainForm
{
    private Label labelCatalog = null!;
    private DataGridView gridCars = null!;
    private Label labelDays = null!;
    private NumericUpDown numericDays = null!;
    private Label labelTotal = null!;
    private Button buttonRent = null!;
    private Label labelHistory = null!;
    private DataGridView gridHistory = null!;
    private Button buttonReturn = null!;
    private Button buttonLogout = null!;

    private DataGridViewTextBoxColumn gridCarsIdColumn = null!;
    private DataGridViewTextBoxColumn gridCarsNameColumn = null!;
    private DataGridViewTextBoxColumn gridCarsNumberColumn = null!;
    private DataGridViewTextBoxColumn gridCarsPriceColumn = null!;
    private DataGridViewTextBoxColumn gridCarsStatusColumn = null!;
    private DataGridViewTextBoxColumn gridHistoryIdColumn = null!;
    private DataGridViewTextBoxColumn gridHistoryNameColumn = null!;
    private DataGridViewTextBoxColumn gridHistoryStartColumn = null!;
    private DataGridViewTextBoxColumn gridHistoryDaysColumn = null!;
    private DataGridViewTextBoxColumn gridHistoryPriceColumn = null!;
    private DataGridViewTextBoxColumn gridHistoryStatusColumn = null!;

    private void InitializeComponent()
    {
        labelCatalog = new Label();
        gridCars = new DataGridView();
        labelDays = new Label();
        numericDays = new NumericUpDown();
        labelTotal = new Label();
        buttonRent = new Button();
        labelHistory = new Label();
        gridHistory = new DataGridView();
        buttonReturn = new Button();
        buttonLogout = new Button();
        gridCarsIdColumn = new DataGridViewTextBoxColumn();
        gridCarsNameColumn = new DataGridViewTextBoxColumn();
        gridCarsNumberColumn = new DataGridViewTextBoxColumn();
        gridCarsPriceColumn = new DataGridViewTextBoxColumn();
        gridCarsStatusColumn = new DataGridViewTextBoxColumn();
        gridHistoryIdColumn = new DataGridViewTextBoxColumn();
        gridHistoryNameColumn = new DataGridViewTextBoxColumn();
        gridHistoryStartColumn = new DataGridViewTextBoxColumn();
        gridHistoryDaysColumn = new DataGridViewTextBoxColumn();
        gridHistoryPriceColumn = new DataGridViewTextBoxColumn();
        gridHistoryStatusColumn = new DataGridViewTextBoxColumn();
        SuspendLayout();

        labelCatalog.Name = "labelCatalog";
        labelCatalog.Location = new Point(15, 12);
        labelCatalog.Size = new Size(320, 26);
        labelCatalog.Text = "Каталог автомобилей";
        Controls.Add(labelCatalog);

        gridCars.Name = "gridCars";
        gridCars.Location = new Point(15, 40);
        gridCars.Size = new Size(790, 200);
        gridCars.ReadOnly = true;
        gridCars.AllowUserToAddRows = false;
        gridCars.AllowUserToDeleteRows = false;
        gridCars.MultiSelect = false;
        gridCars.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridCars.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridCars.RowHeadersVisible = false;
        gridCarsIdColumn.Name = "gridCarsIdColumn";
        gridCarsIdColumn.HeaderText = "Код";
        gridCarsNameColumn.Name = "gridCarsNameColumn";
        gridCarsNameColumn.HeaderText = "Автомобиль";
        gridCarsNumberColumn.Name = "gridCarsNumberColumn";
        gridCarsNumberColumn.HeaderText = "Гос. номер";
        gridCarsPriceColumn.Name = "gridCarsPriceColumn";
        gridCarsPriceColumn.HeaderText = "Руб./сутки";
        gridCarsStatusColumn.Name = "gridCarsStatusColumn";
        gridCarsStatusColumn.HeaderText = "Статус";
        gridCars.Columns.AddRange(
            gridCarsIdColumn, gridCarsNameColumn, gridCarsNumberColumn,
            gridCarsPriceColumn, gridCarsStatusColumn);
        Controls.Add(gridCars);

        labelDays.Name = "labelDays";
        labelDays.Location = new Point(15, 258);
        labelDays.Size = new Size(58, 26);
        labelDays.Text = "Суток:";
        Controls.Add(labelDays);

        numericDays.Name = "numericDays";
        numericDays.Location = new Point(75, 255);
        numericDays.Size = new Size(65, 30);
        numericDays.Minimum = 1;
        numericDays.Maximum = 30;
        numericDays.Value = 1;
        Controls.Add(numericDays);

        labelTotal.Name = "labelTotal";
        labelTotal.Location = new Point(155, 258);
        labelTotal.Size = new Size(230, 26);
        labelTotal.Text = "Выберите автомобиль";
        Controls.Add(labelTotal);

        buttonRent.Name = "buttonRent";
        buttonRent.Location = new Point(390, 250);
        buttonRent.Size = new Size(190, 35);
        buttonRent.Text = "Оформить прокат";
        buttonRent.Click += buttonRent_Click;
        Controls.Add(buttonRent);

        labelHistory.Name = "labelHistory";
        labelHistory.Location = new Point(15, 300);
        labelHistory.Size = new Size(320, 26);
        labelHistory.Text = "Мои прокаты";
        Controls.Add(labelHistory);

        gridHistory.Name = "gridHistory";
        gridHistory.Location = new Point(15, 330);
        gridHistory.Size = new Size(790, 165);
        gridHistory.ReadOnly = true;
        gridHistory.AllowUserToAddRows = false;
        gridHistory.AllowUserToDeleteRows = false;
        gridHistory.MultiSelect = false;
        gridHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridHistory.RowHeadersVisible = false;
        gridHistoryIdColumn.Name = "gridHistoryIdColumn";
        gridHistoryIdColumn.HeaderText = "№ проката";
        gridHistoryNameColumn.Name = "gridHistoryNameColumn";
        gridHistoryNameColumn.HeaderText = "Автомобиль";
        gridHistoryStartColumn.Name = "gridHistoryStartColumn";
        gridHistoryStartColumn.HeaderText = "Начало";
        gridHistoryDaysColumn.Name = "gridHistoryDaysColumn";
        gridHistoryDaysColumn.HeaderText = "Суток";
        gridHistoryPriceColumn.Name = "gridHistoryPriceColumn";
        gridHistoryPriceColumn.HeaderText = "Стоимость";
        gridHistoryStatusColumn.Name = "gridHistoryStatusColumn";
        gridHistoryStatusColumn.HeaderText = "Статус";
        gridHistory.Columns.AddRange(
            gridHistoryIdColumn, gridHistoryNameColumn, gridHistoryStartColumn,
            gridHistoryDaysColumn, gridHistoryPriceColumn, gridHistoryStatusColumn);
        Controls.Add(gridHistory);

        buttonReturn.Name = "buttonReturn";
        buttonReturn.Location = new Point(15, 510);
        buttonReturn.Size = new Size(210, 35);
        buttonReturn.Text = "Вернуть автомобиль";
        buttonReturn.Click += buttonReturn_Click;
        Controls.Add(buttonReturn);

        buttonLogout.Name = "buttonLogout";
        buttonLogout.Location = new Point(595, 510);
        buttonLogout.Size = new Size(210, 35);
        buttonLogout.Text = "Выйти из аккаунта";
        buttonLogout.Click += buttonLogout_Click;
        Controls.Add(buttonLogout);

        ClientSize = new Size(820, 560);
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        AutoScaleMode = AutoScaleMode.Font;
        Font = new Font("Segoe UI", 10F);
        Text = "Прокат автомобилей";
        AcceptButton = buttonRent;
        gridCars.SelectionChanged += PriceChanged;
        numericDays.ValueChanged += PriceChanged;
        ResumeLayout(false);
        PerformLayout();
    }
}
