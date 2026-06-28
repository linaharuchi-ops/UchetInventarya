using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SportInventoryApp
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            LoadCategories();
            LoadInventory();
        }
        private void LoadCategories()
        {
            try
            {
                string sql = "SELECT DISTINCT категория FROM Инвентарь ORDER BY категория";
                DataTable dt = ConnectionHelper.ExecuteQuery(sql);

                cmbCategoryFilter.Items.Clear();
                cmbCategoryFilter.Items.Add("Все категории");
                foreach (DataRow row in dt.Rows)
                {
                    cmbCategoryFilter.Items.Add(row["категория"].ToString());
                }
                cmbCategoryFilter.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadInventory()
        {
            try
            {
                string sql = @"SELECT 
                                id_инвентаря,
                                название,
                                категория,
                                количество,
                                состояние,
                                срок_службы,
                                дата_постановки
                              FROM Инвентарь";

                DataTable dt = ConnectionHelper.ExecuteQuery(sql);
                dgvInventory.DataSource = dt;

                dgvInventory.Columns["id_инвентаря"].HeaderText = "ID";
                dgvInventory.Columns["название"].HeaderText = "Название";
                dgvInventory.Columns["категория"].HeaderText = "Категория";
                dgvInventory.Columns["количество"].HeaderText = "Количество";
                dgvInventory.Columns["состояние"].HeaderText = "Состояние";
                dgvInventory.Columns["срок_службы"].HeaderText = "Срок службы (мес.)";
                dgvInventory.Columns["дата_постановки"].HeaderText = "Дата постановки";

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки инвентаря: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void FilterByCategory()
        {
            try
            {
                string category = cmbCategoryFilter.SelectedItem?.ToString();

                if (string.IsNullOrEmpty(category) || category == "Все категории")
                {
                    LoadInventory();
                    return;
                }

                string sql = @"SELECT 
                                id_инвентаря,
                                название,
                                категория,
                                количество,
                                состояние,
                                срок_службы,
                                дата_постановки
                              FROM Инвентарь
                              WHERE категория = @category";

                SqlParameter param = new SqlParameter("@category", category);
                DataTable dt = ConnectionHelper.ExecuteQuery(sql, param);
                dgvInventory.DataSource = dt;

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка фильтрации: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterByCategory();
        }
        private void btnIssue_Click(object sender, EventArgs e)
        {
            IssueForm issueForm = new IssueForm();
            issueForm.ShowDialog();
            LoadInventory();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadInventory();
            LoadCategories();
            MessageBox.Show("Список инвентаря обновлен", "Обновление", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvInventory.SelectedRows.Count == 0)
            {
                MessageBox.Show("Выберите инвентарь для редактирования", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int inventoryId = Convert.ToInt32(dgvInventory.SelectedRows[0].Cells["id_инвентаря"].Value);

            // Используем using для автоматического освобождения ресурсов
            using (EditForm editForm = new EditForm(inventoryId))
            {
                // Показываем форму как диалог
                DialogResult result = editForm.ShowDialog();

                // После закрытия формы обновляем список
                if (result == DialogResult.OK)
                {
                    LoadInventory();
                }
            }
        }
    }
}
