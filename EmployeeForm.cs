
using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonnelSystem.Managers;
using PersonnelSystem.Models;
using PersonnelSystem.Services;

namespace PersonnelSystem
{
    public partial class EmployeeForm : Form
    {
        private readonly IPersonnelManager manager;
        private readonly IEmployeePhotoStorage photoStorage;

        // Личные и рабочие данные
        private TextBox txtFullName = new TextBox();
        private ComboBox cmbGender = new ComboBox();
        private DateTimePicker dtpBirthDate = new DateTimePicker();
        private TextBox txtBirthPlace = new TextBox();
        private TextBox txtAddress = new TextBox();
        private TextBox txtPhone = new TextBox();
        private TextBox txtEmail = new TextBox();

        // Образование
        private ComboBox cmbEducationLevel = new ComboBox();
        private TextBox txtInstitution = new TextBox();
        private NumericUpDown numGraduationYear = new NumericUpDown();
        private TextBox txtSpecialty = new TextBox();
        private TextBox txtEducationDocument = new TextBox();

        // Ученая степень и должность
        private ComboBox cmbDegree = new ComboBox();
        private ComboBox cmbAcademicTitle = new ComboBox();
        private TextBox txtDepartment = new TextBox();
        private TextBox txtPosition = new TextBox();
        private DateTimePicker dtpWorkStartDate = new DateTimePicker();

        // Паспорт
        private TextBox txtPassportNumber = new TextBox();
        private DateTimePicker dtpPassportDate = new DateTimePicker();
        private TextBox txtPassportIssuedBy = new TextBox();

        // Фотография
        private TextBox txtPhotoPath = new TextBox();
        private Button btnChoosePhoto = new Button();

        // Связанные записи
        private BindingList<PreviousWork> previousWorks =
            new BindingList<PreviousWork>();

        private BindingList<PositionChange> positionChanges =
            new BindingList<PositionChange>();

        private BindingList<DisciplinaryAction> actions =
            new BindingList<DisciplinaryAction>();

        private BindingList<Reward> rewards =
            new BindingList<Reward>();

        private DataGridView dgvPreviousWorks;
        private DataGridView dgvPositionChanges;
        private DataGridView dgvActions;
        private DataGridView dgvRewards;
        private readonly Employee existingEmployee;
        private readonly bool readOnly;

        public EmployeeForm() : this(null, false, new PersonnelManager(), new EmployeePhotoStorage()) { }

        public EmployeeForm(Employee employee, bool viewOnly = false)
            : this(employee, viewOnly, new PersonnelManager(), new EmployeePhotoStorage()) { }

        public EmployeeForm(Employee employee, bool viewOnly, IPersonnelManager manager, IEmployeePhotoStorage photoStorage)
        {
            if (manager == null) throw new ArgumentNullException("manager");
            if (photoStorage == null) throw new ArgumentNullException("photoStorage");
            this.manager = manager;
            this.photoStorage = photoStorage;
            existingEmployee = employee;
            readOnly = viewOnly;
            BuildInterface();
            if (existingEmployee != null) LoadEmployee(existingEmployee);
            if (readOnly) SetReadOnly();
        }

        private void BuildInterface()
        {
            Text = existingEmployee == null ? "Добавление сотрудника" : (readOnly ? "Карточка сотрудника" : "Редактирование сотрудника");
            Size = new Size(1000, 750);
            MinimumSize = new Size(900, 650);
            StartPosition = FormStartPosition.CenterParent;
            Font = new Font("Segoe UI", 9F);

            TableLayoutPanel root = new TableLayoutPanel();
            root.Dock = DockStyle.Fill;
            root.ColumnCount = 1;
            root.RowCount = 3;

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 55));

            root.RowStyles.Add(
                new RowStyle(SizeType.Percent, 100));

            root.RowStyles.Add(
                new RowStyle(SizeType.Absolute, 65));

            Label title = new Label();
            title.Text = "КАРТОЧКА СОТРУДНИКА";
            title.Dock = DockStyle.Fill;
            title.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            title.TextAlign = ContentAlignment.MiddleCenter;

            TabControl tabs = new TabControl();
            tabs.Dock = DockStyle.Fill;

            tabs.TabPages.Add(CreateBasicInfoTab());

            dgvPreviousWorks = CreateHistoryGrid(previousWorks);
            SetColumnHeader(dgvPreviousWorks, "CompanyName", "Предприятие");
            SetColumnHeader(dgvPreviousWorks, "Address", "Адрес");
            SetColumnHeader(dgvPreviousWorks, "Phone", "Телефон");
            SetColumnHeader(dgvPreviousWorks, "WorkPeriod", "Период работы");
            SetColumnHeader(dgvPreviousWorks, "LastPosition", "Должность");
            SetColumnHeader(dgvPreviousWorks, "DismissalReason", "Причина увольнения");

            tabs.TabPages.Add(
                CreateHistoryTab("Предыдущая работа",
                dgvPreviousWorks,
                "Добавляй записи в последнюю строку таблицы."));

            dgvPositionChanges = CreateHistoryGrid(positionChanges);
            SetColumnHeader(dgvPositionChanges, "NewPosition", "Новая должность");
            SetColumnHeader(dgvPositionChanges, "NewDepartment", "Новое подразделение");
            SetColumnHeader(dgvPositionChanges, "Reason", "Причина");
            SetColumnHeader(dgvPositionChanges, "OrderDate", "Дата приказа");
            SetColumnHeader(dgvPositionChanges, "OrderNumber", "Номер приказа");
            SetDateColumn(dgvPositionChanges);

            tabs.TabPages.Add(
                CreateHistoryTab("Перемещения",
                dgvPositionChanges,
                "Здесь указываются изменения должности и соответствующие приказы."));

            dgvActions = CreateHistoryGrid(actions);
            SetColumnHeader(dgvActions, "ActionType", "Вид взыскания");
            SetColumnHeader(dgvActions, "Description", "Описание");
            SetColumnHeader(dgvActions, "OrderDate", "Дата приказа");
            SetColumnHeader(dgvActions, "OrderNumber", "Номер приказа");
            SetDateColumn(dgvActions);

            tabs.TabPages.Add(
                CreateHistoryTab("Взыскания",
                dgvActions,
                "Заполняй сведения о взысканиях сотрудника."));

            dgvRewards = CreateHistoryGrid(rewards);
            SetColumnHeader(dgvRewards, "RewardType", "Вид поощрения");
            SetColumnHeader(dgvRewards, "Description", "Описание");
            SetColumnHeader(dgvRewards, "OrderDate", "Дата приказа");
            SetColumnHeader(dgvRewards, "OrderNumber", "Номер приказа");
            SetDateColumn(dgvRewards);

            tabs.TabPages.Add(
                CreateHistoryTab("Поощрения",
                dgvRewards,
                "Заполняй сведения о поощрениях сотрудника."));

            FlowLayoutPanel footer = new FlowLayoutPanel();
            footer.Dock = DockStyle.Fill;
            footer.FlowDirection = FlowDirection.RightToLeft;
            footer.WrapContents = false;
            footer.Padding = new Padding(10);

            Button btnCancel = new Button();
            btnCancel.Text = "Отмена";
            btnCancel.Width = 120;
            btnCancel.Height = 35;
            btnCancel.DialogResult = DialogResult.Cancel;

            Button btnSave = new Button();
            btnSave.Text = "Сохранить";
            btnSave.Width = 140;
            btnSave.Height = 35;
            btnSave.Click += SaveEmployee;

            footer.Controls.Add(btnCancel);
            footer.Controls.Add(btnSave);

            root.Controls.Add(title, 0, 0);
            root.Controls.Add(tabs, 0, 1);
            root.Controls.Add(footer, 0, 2);

            Controls.Add(root);

            AcceptButton = btnSave;
            CancelButton = btnCancel;
        }

        private TabPage CreateBasicInfoTab()
        {
            TabPage page = new TabPage("Основные сведения");

            Panel panel = new Panel();
            panel.Dock = DockStyle.Fill;
            panel.AutoScroll = true;
            panel.Padding = new Padding(10);

            TableLayoutPanel table = new TableLayoutPanel();
            table.Dock = DockStyle.Top;
            table.AutoSize = true;
            table.ColumnCount = 4;

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 17));

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33));

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 17));

            table.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 33));

            cmbGender.Items.AddRange(
                new object[] { "Мужской", "Женский" });

            cmbEducationLevel.Items.AddRange(
                new object[] {
                    "Среднее общее",
                    "Среднее профессиональное",
                    "Высшее",
                    "Послевузовское",
                    "Другое"
                });

            cmbDegree.Items.AddRange(
                new object[] {
                    "Не имеется",
                    "Кандидат наук",
                    "Доктор наук"
                });

            cmbAcademicTitle.Items.AddRange(
                new object[] {
                    "Не имеется",
                    "Доцент",
                    "Профессор"
                });

            cmbDegree.SelectedIndex = 0;
            cmbAcademicTitle.SelectedIndex = 0;

            ConfigureCombo(cmbGender);
            ConfigureCombo(cmbEducationLevel);
            ConfigureCombo(cmbDegree);
            ConfigureCombo(cmbAcademicTitle);

            ConfigureDate(dtpBirthDate);
            ConfigureDate(dtpPassportDate);
            ConfigureDate(dtpWorkStartDate);

            numGraduationYear.Minimum = 1900;
            numGraduationYear.Maximum = DateTime.Today.Year;
            numGraduationYear.Value = DateTime.Today.Year;

            AddField(table, "ФИО:", txtFullName,
                "Пол:", cmbGender);

            AddField(table, "Дата рождения:", dtpBirthDate,
                "Место рождения:", txtBirthPlace);

            AddField(table, "Домашний адрес:", txtAddress,
                "Телефон:", txtPhone);
            AddField(table, "Email:", txtEmail);

            AddField(table, "Образование:", cmbEducationLevel,
                "Учебное заведение:", txtInstitution);

            AddField(table, "Год окончания:", numGraduationYear,
                "Специальность:", txtSpecialty);

            AddField(table, "Документ об образовании:", txtEducationDocument,
                "Ученая степень:", cmbDegree);

            AddField(table, "Ученое звание:", cmbAcademicTitle,
                "Подразделение:", txtDepartment);

            AddField(table, "Должность:", txtPosition,
                "Начало работы:", dtpWorkStartDate);

            AddField(table, "Номер паспорта:", txtPassportNumber,
                "Дата выдачи:", dtpPassportDate);

            AddField(table, "Кем выдан паспорт:", txtPassportIssuedBy);

            txtPhotoPath.ReadOnly = true;

            TableLayoutPanel photoPanel = new TableLayoutPanel();
            photoPanel.Dock = DockStyle.Fill;
            photoPanel.Height = 34;
            photoPanel.ColumnCount = 2;

            photoPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 75));

            photoPanel.ColumnStyles.Add(
                new ColumnStyle(SizeType.Percent, 25));

            btnChoosePhoto.Text = "Выбрать фото";
            btnChoosePhoto.Dock = DockStyle.Fill;
            btnChoosePhoto.Click += ChoosePhoto;

            txtPhotoPath.Dock = DockStyle.Fill;

            photoPanel.Controls.Add(txtPhotoPath, 0, 0);
            photoPanel.Controls.Add(btnChoosePhoto, 1, 0);

            AddField(table, "Фотография:", photoPanel);

            panel.Controls.Add(table);
            page.Controls.Add(panel);

            return page;
        }

        private void AddField(
            TableLayoutPanel table,
            string labelOne,
            Control controlOne,
            string labelTwo = null,
            Control controlTwo = null)
        {
            int row = table.RowCount;
            table.RowCount++;

            table.RowStyles.Add(
                new RowStyle(SizeType.AutoSize));

            Label firstLabel = new Label();
            firstLabel.Text = labelOne;
            firstLabel.AutoSize = true;
            firstLabel.Anchor = AnchorStyles.Left;
            firstLabel.Margin = new Padding(3, 9, 8, 3);

            table.Controls.Add(firstLabel, 0, row);

            PrepareInput(controlOne);
            table.Controls.Add(controlOne, 1, row);

            if (controlTwo != null)
            {
                Label secondLabel = new Label();
                secondLabel.Text = labelTwo;
                secondLabel.AutoSize = true;
                secondLabel.Anchor = AnchorStyles.Left;
                secondLabel.Margin = new Padding(3, 9, 8, 3);

                table.Controls.Add(secondLabel, 2, row);

                PrepareInput(controlTwo);
                table.Controls.Add(controlTwo, 3, row);
            }
            else
            {
                table.SetColumnSpan(controlOne, 3);
            }
        }

        private void PrepareInput(Control control)
        {
            control.Dock = DockStyle.Fill;
            control.Margin = new Padding(3, 4, 10, 4);
            control.Font = new Font("Segoe UI", 9F);
        }

        private void ConfigureCombo(ComboBox combo)
        {
            combo.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void ConfigureDate(DateTimePicker picker)
        {
            picker.Format = DateTimePickerFormat.Short;
            picker.MaxDate = DateTime.Today;
        }

        private TabPage CreateHistoryTab(
            string title,
            DataGridView grid,
            string hint)
        {
            TabPage page = new TabPage(title);

            Label info = new Label();
            info.Text = hint;
            info.Dock = DockStyle.Top;
            info.Height = 35;
            info.TextAlign = ContentAlignment.MiddleLeft;
            info.Padding = new Padding(8, 0, 0, 0);

            grid.Dock = DockStyle.Fill;

            page.Controls.Add(grid);
            page.Controls.Add(info);

            return page;
        }


        private DataGridView CreateHistoryGrid<T>(
            BindingList<T> source)
        {
            DataGridView grid = new DataGridView();

            grid.AutoGenerateColumns = true;
            grid.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            grid.AllowUserToAddRows = true;
            grid.AllowUserToDeleteRows = true;
            grid.ReadOnly = false;

            grid.RowHeadersVisible = false;
            grid.SelectionMode =
                DataGridViewSelectionMode.CellSelect;

            grid.EditMode = DataGridViewEditMode.EditOnEnter;

            // Устанавливаем русские названия после создания столбцов
            grid.DataBindingComplete += (sender, e) =>
            {
                SetColumnHeader(grid, "CompanyName", "Предприятие");
                SetColumnHeader(grid, "Address", "Адрес");
                SetColumnHeader(grid, "Phone", "Телефон");
                SetColumnHeader(grid, "WorkPeriod", "Период работы");
                SetColumnHeader(grid, "LastPosition", "Должность при увольнении");
                SetColumnHeader(grid, "DismissalReason", "Причина увольнения");

                SetColumnHeader(grid, "NewPosition", "Новая должность");
                SetColumnHeader(grid, "NewDepartment", "Новое подразделение");
                SetColumnHeader(grid, "Reason", "Причина");
                SetColumnHeader(grid, "OrderDate", "Дата приказа");
                SetColumnHeader(grid, "OrderNumber", "Номер приказа");

                SetColumnHeader(grid, "ActionType", "Вид взыскания");
                SetColumnHeader(grid, "RewardType", "Вид поощрения");
                SetColumnHeader(grid, "Description", "Описание");
                if (grid.Columns.Contains("Id")) grid.Columns["Id"].Visible = false;
                if (grid.Columns.Contains("RecordType")) grid.Columns["RecordType"].Visible = false;

                SetDateColumn(grid);
            };

            grid.DataSource = source;

            return grid;
        }


        private void SetColumnHeader(
            DataGridView grid,
            string columnName,
            string header)
        {
            if (grid.Columns.Contains(columnName))
            {
                grid.Columns[columnName].HeaderText = header;
            }
        }

        private void SetDateColumn(DataGridView grid)
        {
            if (grid.Columns.Contains("OrderDate"))
            {
                grid.Columns["OrderDate"]
                    .DefaultCellStyle.Format = "dd.MM.yyyy";
            }
        }

        private void ChoosePhoto(object sender, EventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();

            dialog.Title = "Выбор фотографии сотрудника";
            dialog.Filter =
                "Изображения|*.jpg;*.jpeg;*.png;*.bmp";

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                txtPhotoPath.Text = dialog.FileName;
            }
        }

        private void LoadEmployee(Employee e)
        {
            txtFullName.Text = e.FullName; cmbGender.SelectedItem = e.Gender;
            dtpBirthDate.Value = ValidDate(e.BirthDate); txtBirthPlace.Text = e.BirthPlace; txtAddress.Text = e.Address; txtPhone.Text = e.Phone;
            cmbEducationLevel.SelectedItem = e.EducationLevel; txtInstitution.Text = e.Institution;
            numGraduationYear.Value = Math.Max(numGraduationYear.Minimum, Math.Min(numGraduationYear.Maximum, e.GraduationYear));
            txtSpecialty.Text = e.Specialty; txtEducationDocument.Text = e.EducationDocument;
            cmbDegree.SelectedItem = e.Degree; cmbAcademicTitle.SelectedItem = e.AcademicTitle;
            txtDepartment.Text = e.Department; txtPosition.Text = e.Position; dtpWorkStartDate.Value = ValidDate(e.WorkStartDate);
            txtPassportNumber.Text = e.PassportNumber; dtpPassportDate.Value = ValidDate(e.PassportDate); txtPassportIssuedBy.Text = e.PassportIssuedBy; txtPhotoPath.Text = e.PhotoPath;
            txtEmail.Text = e.Email;
            previousWorks = new BindingList<PreviousWork>(e.PreviousWorks.ToList()); dgvPreviousWorks.DataSource = previousWorks;
            positionChanges = new BindingList<PositionChange>(e.PositionChanges.ToList()); dgvPositionChanges.DataSource = positionChanges;
            actions = new BindingList<DisciplinaryAction>(e.DisciplinaryActions.ToList()); dgvActions.DataSource = actions;
            rewards = new BindingList<Reward>(e.Rewards.ToList()); dgvRewards.DataSource = rewards;
        }

        private DateTime ValidDate(DateTime value) { return value < dtpBirthDate.MinDate || value > dtpBirthDate.MaxDate ? DateTime.Today : value; }

        private void SetReadOnly()
        {
            foreach (Control control in Controls) SetReadOnlyRecursive(control);
            TextBox[] boxes = { txtFullName, txtBirthPlace, txtAddress, txtPhone, txtEmail, txtInstitution, txtSpecialty, txtEducationDocument, txtDepartment, txtPosition, txtPassportNumber, txtPassportIssuedBy, txtPhotoPath };
            foreach (TextBox box in boxes) box.ReadOnly = true;
            ComboBox[] combos = { cmbGender, cmbEducationLevel, cmbDegree, cmbAcademicTitle };
            foreach (ComboBox combo in combos) combo.Enabled = false;
            foreach (DateTimePicker date in new[] { dtpBirthDate, dtpWorkStartDate, dtpPassportDate }) date.Enabled = false;
            numGraduationYear.Enabled = false; btnChoosePhoto.Enabled = false;
            foreach (DataGridView grid in new[] { dgvPreviousWorks, dgvPositionChanges, dgvActions, dgvRewards }) grid.ReadOnly = true;
        }
        private void SetReadOnlyRecursive(Control control) { foreach (Control child in control.Controls) { if (child is Button && child.Text == "Сохранить") child.Visible = false; else SetReadOnlyRecursive(child); } }

        private void SaveEmployee(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            if (string.IsNullOrWhiteSpace(fullName) || fullName.Length < 5 || fullName.Length > 120 ||
                fullName.Any(c => !char.IsLetter(c) && !char.IsWhiteSpace(c) && c != '-' && c != '.' && c != '\'' && c != '’') ||
                cmbGender.SelectedIndex == -1 ||
                string.IsNullOrWhiteSpace(txtDepartment.Text) ||
                string.IsNullOrWhiteSpace(txtPosition.Text))
            {
                MessageBox.Show(
                    this,
                    "Проверьте ФИО (5–120 символов, буквы и знаки препинания в имени), пол, подразделение и должность.",
                    "Не все данные заполнены",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            string phone = txtPhone.Text.Trim();
            if (!string.IsNullOrWhiteSpace(phone) &&
                (phone.Any(c => !char.IsDigit(c) && c != '+' && c != '-' && c != '(' && c != ')' && !char.IsWhiteSpace(c)) ||
                 phone.Count(char.IsDigit) < 5 || phone.Count(char.IsDigit) > 15 ||
                 (phone.Contains("+") && (phone.IndexOf('+') != 0 || phone.LastIndexOf('+') != 0))))
            {
                MessageBox.Show(this, "Проверьте телефон: допустимы цифры, +, пробелы, дефисы и скобки (от 5 до 15 цифр).", "Некорректный телефон", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            try
            {
                dgvPreviousWorks.EndEdit();
                dgvPositionChanges.EndEdit();
                dgvActions.EndEdit();
                dgvRewards.EndEdit();

                if (dtpWorkStartDate.Value.Date < dtpBirthDate.Value.Date)
                    throw new InvalidOperationException("Дата приёма на работу не может быть раньше даты рождения.");

                if (previousWorks.Any(x => x != null &&
                    (!string.IsNullOrWhiteSpace(x.CompanyName) || !string.IsNullOrWhiteSpace(x.Address) ||
                     !string.IsNullOrWhiteSpace(x.Phone) || !string.IsNullOrWhiteSpace(x.WorkPeriod) ||
                     !string.IsNullOrWhiteSpace(x.LastPosition) || !string.IsNullOrWhiteSpace(x.DismissalReason)) &&
                    (string.IsNullOrWhiteSpace(x.CompanyName) || string.IsNullOrWhiteSpace(x.LastPosition) || string.IsNullOrWhiteSpace(x.WorkPeriod))))
                    throw new InvalidOperationException("Для предыдущего места работы укажите предприятие, должность и период работы.");
                foreach (PreviousWork work in previousWorks)
                {
                    DateTime periodStart, periodEnd;
                    if (work != null && HasPeriodSeparator(work.WorkPeriod) && !TryParseWorkPeriod(work.WorkPeriod, out periodStart, out periodEnd))
                        throw new InvalidOperationException("Укажите период предыдущей работы как годы или даты, например: 2018–2022 либо 01.04.2018 – 31.05.2022.");
                    if (work != null && TryParseWorkPeriod(work.WorkPeriod, out periodStart, out periodEnd))
                    {
                        if (periodEnd < periodStart)
                            throw new InvalidOperationException("В периоде предыдущей работы дата увольнения не может быть раньше даты приёма.");
                        if (periodStart.Date < dtpBirthDate.Value.Date || periodEnd.Date > DateTime.Today)
                            throw new InvalidOperationException("Проверьте даты предыдущей работы: они должны быть после даты рождения и не выходить в будущее.");
                    }
                }
                if (positionChanges.Any(x => x != null &&
                    (!string.IsNullOrWhiteSpace(x.Reason) || !string.IsNullOrWhiteSpace(x.OrderNumber)) &&
                    string.IsNullOrWhiteSpace(x.NewPosition)))
                    throw new InvalidOperationException("Для кадрового перемещения укажите новую должность.");
                if (positionChanges.Any(x => x != null && !string.IsNullOrWhiteSpace(x.NewPosition) && x.OrderDate != DateTime.MinValue && (x.OrderDate.Date < dtpWorkStartDate.Value.Date || x.OrderDate.Date > DateTime.Today)))
                    throw new InvalidOperationException("Проверьте дату кадрового перемещения: она должна быть не раньше приёма и не позже сегодняшнего дня.");
                if (actions.Any(x => x != null && !string.IsNullOrWhiteSpace(x.OrderNumber) && string.IsNullOrWhiteSpace(x.ActionType)))
                    throw new InvalidOperationException("Для записи о взыскании укажите его вид.");
                if (rewards.Any(x => x != null && !string.IsNullOrWhiteSpace(x.OrderNumber) && string.IsNullOrWhiteSpace(x.RewardType)))
                    throw new InvalidOperationException("Для записи о поощрении укажите его вид.");
                if (actions.Any(x => x != null && !string.IsNullOrWhiteSpace(x.ActionType) && x.OrderDate != DateTime.MinValue && (x.OrderDate.Date < dtpWorkStartDate.Value.Date || x.OrderDate.Date > DateTime.Today)) ||
                    rewards.Any(x => x != null && !string.IsNullOrWhiteSpace(x.RewardType) && x.OrderDate != DateTime.MinValue && (x.OrderDate.Date < dtpWorkStartDate.Value.Date || x.OrderDate.Date > DateTime.Today)))
                    throw new InvalidOperationException("Проверьте дату приказа о взыскании или поощрении: она должна быть не раньше приёма и не позже сегодняшнего дня.");

                Employee employee = existingEmployee ?? new Employee();

                employee.FullName = txtFullName.Text.Trim();
                employee.Gender = cmbGender.Text;
                employee.BirthDate = dtpBirthDate.Value;
                employee.BirthPlace = txtBirthPlace.Text.Trim();

                employee.Address = txtAddress.Text.Trim();
                employee.Phone = txtPhone.Text.Trim();
                employee.Email = txtEmail.Text.Trim();

                employee.EducationLevel = cmbEducationLevel.Text;
                employee.Institution = txtInstitution.Text.Trim();
                employee.GraduationYear = (int)numGraduationYear.Value;
                employee.Specialty = txtSpecialty.Text.Trim();
                employee.EducationDocument = txtEducationDocument.Text.Trim();

                employee.Degree = cmbDegree.Text;
                employee.AcademicTitle = cmbAcademicTitle.Text;

                employee.Department = txtDepartment.Text.Trim();
                employee.Position = txtPosition.Text.Trim();
                employee.WorkStartDate = dtpWorkStartDate.Value;

                employee.PassportNumber = txtPassportNumber.Text.Trim();
                employee.PassportDate = dtpPassportDate.Value;
                employee.PassportIssuedBy = txtPassportIssuedBy.Text.Trim();

                employee.PhotoPath = photoStorage.Store(txtPhotoPath.Text);

                employee.ReplacePreviousWorks(previousWorks.Where(x => !string.IsNullOrWhiteSpace(x.CompanyName)));

                employee.ReplacePositionChanges(positionChanges
                    .Where(x =>
                        !string.IsNullOrWhiteSpace(x.NewPosition) ||
                        !string.IsNullOrWhiteSpace(x.NewDepartment) || !string.IsNullOrWhiteSpace(x.Reason) || !string.IsNullOrWhiteSpace(x.OrderNumber)));

                employee.ReplaceDisciplinaryActions(actions.Where(x => !string.IsNullOrWhiteSpace(x.ActionType) || !string.IsNullOrWhiteSpace(x.OrderNumber) || !string.IsNullOrWhiteSpace(x.Description)));

                employee.ReplaceRewards(rewards.Where(x => !string.IsNullOrWhiteSpace(x.RewardType) || !string.IsNullOrWhiteSpace(x.OrderNumber) || !string.IsNullOrWhiteSpace(x.Description)));

                foreach (PositionChange item in employee.PositionChanges)
                {
                    if (item.OrderDate == DateTime.MinValue)
                        item.OrderDate = DateTime.Today;
                }

                foreach (DisciplinaryAction item in employee.DisciplinaryActions)
                {
                    if (item.OrderDate == DateTime.MinValue)
                        item.OrderDate = DateTime.Today;
                }

                foreach (Reward item in employee.Rewards)
                {
                    if (item.OrderDate == DateTime.MinValue)
                        item.OrderDate = DateTime.Today;
                }

                if (existingEmployee == null) manager.AddEmployee(employee); else manager.UpdateEmployee(existingEmployee.Id, employee);

                MessageBox.Show(
                    this,
                    "Сотрудник успешно сохранён!",
                    "Готово",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                // После ошибки проверки повторно привязываем таблицу к той же
                // коллекции. DataGridView может показать пустую строку добавления,
                // хотя запись уже находится в BindingList.
                dgvPreviousWorks.DataSource = null;
                dgvPreviousWorks.DataSource = previousWorks;

                MessageBox.Show(
                    this,
                    "Не удалось сохранить сотрудника:\n" + ex.Message,
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool TryParseWorkPeriod(string period, out DateTime start, out DateTime end)
        {
            start = end = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(period)) return false;
            string[] parts = period.Split(new[] { " - ", " – ", " — ", " по ", "–", "—" }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2 && period.IndexOf('-') >= 0)
                parts = period.Split(new[] { '-' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 2) return false;
            return TryParsePeriodDate(parts[0].Trim(), out start) && TryParsePeriodDate(parts[1].Trim(), out end);
        }

        private bool HasPeriodSeparator(string period)
        {
            return !string.IsNullOrWhiteSpace(period) &&
                (period.IndexOf('-') >= 0 || period.IndexOf('–') >= 0 || period.IndexOf('—') >= 0 || period.IndexOf(" по ", StringComparison.CurrentCultureIgnoreCase) >= 0);
        }

        private bool TryParsePeriodDate(string value, out DateTime date)
        {
            int year;
            if (int.TryParse(value, out year) && year >= 1800 && year <= DateTime.Today.Year)
            {
                date = new DateTime(year, 1, 1);
                return true;
            }
            return DateTime.TryParse(value, out date);
        }
    }
}
