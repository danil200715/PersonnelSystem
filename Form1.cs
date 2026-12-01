using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using PersonnelSystem.Managers;
using PersonnelSystem.Services;

namespace PersonnelSystem
{
    public partial class Form1 : Form
    {
        private readonly IPersonnelManager manager;
        private readonly IEmployeePhotoStorage photoStorage;
        private DataGridView dgvEmployees;
        private TextBox txtSearch;
        private Label lblTitle;
        private Button btnAdd, btnEdit, btnDetails, btnDelete;

        public Form1() : this(new PersonnelManager(), new EmployeePhotoStorage()) { }

        public Form1(IPersonnelManager manager, IEmployeePhotoStorage photoStorage)
        {
            if (manager == null) throw new ArgumentNullException("manager");
            if (photoStorage == null) throw new ArgumentNullException("photoStorage");
            this.manager = manager;
            this.photoStorage = photoStorage;
            BuildInterface(); EnsureDemoEmployees(); LoadEmployees();
        }

        private void EnsureDemoEmployees()
        {
            try
            {
                manager.InitializeDemoEmployees(DemoDataFactory.CreateTwelve());
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось подготовить демонстрационные данные: " + ex.Message, "Ошибка хранилища", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void BuildInterface()
        {
            Text = "Кадровая система университета"; ClientSize = new Size(1100, 650);
            StartPosition = FormStartPosition.CenterScreen; Font = new Font("Segoe UI", 9F);
            lblTitle = new Label { Text = "КАДРОВАЯ СИСТЕМА УНИВЕРСИТЕТА", Font = new Font("Segoe UI", 16F, FontStyle.Bold), AutoSize = true, Location = new Point(25, 20) };
            txtSearch = new TextBox { Location = new Point(25, 65), Width = 400 };
            txtSearch.TextChanged += (s, e) => LoadEmployees();
            Label searchLabel = new Label { Text = "Поиск по ФИО, подразделению или должности:", AutoSize = true, Location = new Point(430, 68) };
            dgvEmployees = new DataGridView { Name = "dgvEmployees", Location = new Point(25, 100), Size = new Size(1030, 430), ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, MultiSelect = false, RowHeadersVisible = false };
            btnAdd = CreateButton("Добавить", 25, (s,e) => OpenEmployee(false));
            btnEdit = CreateButton("Изменить", 285, (s,e) => OpenEmployee(true));
            btnDetails = CreateButton("Подробнее", 545, (s,e) => OpenEmployee(true, true));
            btnDelete = CreateButton("Удалить", 805, DeleteSelected);
            Controls.AddRange(new Control[] { lblTitle, txtSearch, searchLabel, dgvEmployees, btnAdd, btnEdit, btnDetails, btnDelete });
            dgvEmployees.CellDoubleClick += (s,e) => { if (e.RowIndex >= 0) OpenEmployee(true, true); };
        }

        private Button CreateButton(string text, int x, EventHandler handler)
        {
            var button = new Button { Text = text, Location = new Point(x, 550), Size = new Size(220, 40), Font = new Font("Segoe UI", 10F) };
            button.Click += handler; return button;
        }

        private int? SelectedId()
        {
            if (dgvEmployees.CurrentRow == null || dgvEmployees.CurrentRow.Cells["Id"].Value == null) return null;
            int id; return int.TryParse(dgvEmployees.CurrentRow.Cells["Id"].Value.ToString(), out id) ? id : (int?)null;
        }

        private void OpenEmployee(bool edit, bool readOnly = false)
        {
            var id = SelectedId();
            if (edit && !id.HasValue) { MessageBox.Show(this, "Выберите сотрудника.", "Кадры", MessageBoxButtons.OK, MessageBoxIcon.Information); return; }
            try
            {
                var employee = edit ? manager.GetEmployeeById(id.Value) : null;
                if (edit && employee == null)
                {
                    MessageBox.Show(this, "Карточка не найдена или повреждена. Список будет обновлён.", "Кадры", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    LoadEmployees();
                    return;
                }
                using (var form = new EmployeeForm(employee, readOnly, manager, photoStorage))
                    if (form.ShowDialog(this) == DialogResult.OK) LoadEmployees();
            }
            catch (Exception ex) { MessageBox.Show(this, "Не удалось открыть карточку: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void DeleteSelected(object sender, EventArgs e)
        {
            var id = SelectedId(); if (!id.HasValue) { MessageBox.Show(this, "Выберите сотрудника."); return; }
            if (MessageBox.Show(this, "Удалить выбранную карточку сотрудника?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { manager.DeleteEmployee(id.Value); LoadEmployees(); }
            catch (Exception ex) { MessageBox.Show(this, "Не удалось удалить карточку: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void LoadEmployees()
        {
            try
            {
                string search = txtSearch == null ? "" : txtSearch.Text.Trim();

                var employees = manager.GetAllEmployees()
                    .Where(e => string.IsNullOrEmpty(search) ||
                        (e.FullName + " " + e.Department + " " + e.Position)
                        .IndexOf(search, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    .OrderBy(e => e.Id);

                dgvEmployees.DataSource = employees.Select(e => new
                {
                    e.Id,
                    e.FullName,
                    e.Department,
                    e.Position,
                    e.Phone
                }).ToList();

                SetColumnHeader("Id", "№");
                SetColumnHeader("FullName", "ФИО");
                SetColumnHeader("Department", "Подразделение");
                SetColumnHeader("Position", "Должность");
                SetColumnHeader("Phone", "Телефон");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Не удалось загрузить сотрудников: " + ex.Message,
                    "Ошибка чтения", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void SetColumnHeader(string name, string header) { if (dgvEmployees.Columns.Contains(name)) dgvEmployees.Columns[name].HeaderText = header; }
    }
}
