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
    public partial class IssueForm : Form
    {
        public IssueForm()
        {
            InitializeComponent();
            LoadInventory();
            LoadEmployees();
            dtpIssueDate.Value = DateTime.Now;
            dtpReturnPlan.Value = DateTime.Now.AddDays(14);
        }
        private void LoadInventory()
        {
            try
            {
                string sql = @"SELECT id_инвентаря, название, количество 
                              FROM Инвентарь 
                              WHERE состояние = 'активен' AND количество > 0";
                DataTable dt = ConnectionHelper.ExecuteQuery(sql);
                cmbInventory.DisplayMember = "DisplayName";
                cmbInventory.ValueMember = "id_инвентаря";
                dt.Columns.Add("DisplayName", typeof(string), "название + ' (остаток: ' + CAST(количество AS NVARCHAR) + ')'");
                cmbInventory.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки инвентаря: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadEmployees()
        {
            try
            {
                string sql = "SELECT id_сотрудника, фамилия, имя, отчество FROM Сотрудники";
                DataTable dt = ConnectionHelper.ExecuteQuery(sql);
                cmbEmployee.DisplayMember = "FullName";
                cmbEmployee.ValueMember = "id_сотрудника";
                dt.Columns.Add("FullName", typeof(string), "фамилия + ' ' + имя + ' ' + ISNULL(отчество, '')");
                cmbEmployee.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки сотрудников: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void cmbInventory_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbInventory.SelectedValue != null)
            {
                try
                {
                    int inventoryId = Convert.ToInt32(cmbInventory.SelectedValue);
                    string sql = "SELECT количество FROM Инвентарь WHERE id_инвентаря = @id";
                    SqlParameter param = new SqlParameter("@id", inventoryId);
                    object result = ConnectionHelper.ExecuteScalar(sql, param);
                    int qty = result != null ? Convert.ToInt32(result) : 0;
                    lblAvailableQty.Text = $"Доступно: {qty} шт.";
                }
                catch
                {
                    lblAvailableQty.Text = "Доступно: 0";
                }
            }
        }

        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (cmbInventory.SelectedValue == null)
            {
                MessageBox.Show("Выберите инвентарь", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbEmployee.SelectedValue == null)
            {
                MessageBox.Show("Выберите сотрудника", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int inventoryId = Convert.ToInt32(cmbInventory.SelectedValue);
            int employeeId = Convert.ToInt32(cmbEmployee.SelectedValue);
            DateTime issueDate = dtpIssueDate.Value;
            DateTime returnPlan = dtpReturnPlan.Value;

            if (returnPlan <= issueDate)
            {
                MessageBox.Show("Дата возврата должна быть позже даты выдачи", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = @"INSERT INTO Выдачи (id_инвентаря, id_сотрудника, дата_выдачи, дата_возврата_план, статус, примечания)
                              VALUES (@inventoryId, @employeeId, @issueDate, @returnPlan, 'активна', @notes)";

                SqlParameter[] parameters = {
                    new SqlParameter("@inventoryId", inventoryId),
                    new SqlParameter("@employeeId", employeeId),
                    new SqlParameter("@issueDate", issueDate),
                    new SqlParameter("@returnPlan", returnPlan),
                    new SqlParameter("@notes", txtNotes.Text.Trim() ?? "")
                };

                int result = ConnectionHelper.ExecuteNonQuery(sql, parameters);

                string updateSql = "UPDATE Инвентарь SET количество = количество - 1 WHERE id_инвентаря = @id";
                SqlParameter updateParam = new SqlParameter("@id", inventoryId);
                ConnectionHelper.ExecuteNonQuery(updateSql, updateParam);

                if (result > 0)
                {
                    MessageBox.Show("Инвентарь успешно выдан!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    MessageBox.Show("Ошибка при выдаче инвентаря", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
