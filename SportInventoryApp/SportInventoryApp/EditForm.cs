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
    public partial class EditForm : Form
    {
        private int inventoryId;
        private bool isNewRecord;
        private int id;

        public EditForm(int id)
        {
            InitializeComponent();
            this.inventoryId = id;
            this.isNewRecord = false;
            LoadInventoryData(id);
        }
        private void LoadInventoryData(int id)
        {
            try
            {
                string sql = @"SELECT id_инвентаря, название, категория, количество, 
                                      состояние, срок_службы, дата_постановки
                              FROM Инвентарь 
                              WHERE id_инвентаря = @id";

                SqlParameter param = new SqlParameter("@id", id);
                DataTable dt = ConnectionHelper.ExecuteQuery(sql, param);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    lblId.Text = $"ID: {row["id_инвентаря"]}";
                    txtName.Text = row["название"].ToString();

                    LoadCategories();
                    cmbCategory.SelectedItem = row["категория"].ToString();

                    numQuantity.Value = Convert.ToInt32(row["количество"]);
                    cmbStatus.SelectedItem = row["состояние"].ToString();
                    numServiceLife.Value = row["срок_службы"] != DBNull.Value ? Convert.ToInt32(row["срок_службы"]) : 0;
                    dtpDate.Value = Convert.ToDateTime(row["дата_постановки"]);
                }
                else
                {
                    MessageBox.Show("Запись не найдена", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    DialogResult = DialogResult.Cancel;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void LoadCategories()
        {
            try
            {
                string sql = "SELECT DISTINCT категория FROM Инвентарь ORDER BY категория";
                DataTable dt = ConnectionHelper.ExecuteQuery(sql);
                cmbCategory.Items.Clear();
                foreach (DataRow row in dt.Rows)
                {
                    cmbCategory.Items.Add(row["категория"].ToString());
                }
                // Можно добавить возможность ввода новой категории
                cmbCategory.DropDownStyle = ComboBoxStyle.DropDown;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки категорий: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Введите название инвентаря", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(cmbCategory.Text))
            {
                MessageBox.Show("Введите категорию", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string sql = @"UPDATE Инвентарь 
                      SET название = @name,
                          категория = @category,
                          количество = @quantity,
                          состояние = @status,
                          срок_службы = @serviceLife,
                          дата_постановки = @date
                      WHERE id_инвентаря = @id";

                SqlParameter[] parameters = {
            new SqlParameter("@id", inventoryId),
            new SqlParameter("@name", txtName.Text.Trim()),
            new SqlParameter("@category", cmbCategory.Text.Trim()),
            new SqlParameter("@quantity", numQuantity.Value),
            new SqlParameter("@status", cmbStatus.SelectedItem?.ToString() ?? "активен"),
            new SqlParameter("@serviceLife", numServiceLife.Value > 0 ? (object)numServiceLife.Value : DBNull.Value),
            new SqlParameter("@date", dtpDate.Value.Date)
        };

                int result = ConnectionHelper.ExecuteNonQuery(sql, parameters);

                if (result > 0)
                {
                    MessageBox.Show("Данные сохранены успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;  // Устанавливаем результат
                    this.Close();  // Закрываем форму
                }
                else
                {
                    MessageBox.Show("Ошибка при сохранении данных", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                string checkSql = "SELECT COUNT(*) FROM Выдачи WHERE id_инвентаря = @id AND статус = 'активна'";
                SqlParameter checkParam = new SqlParameter("@id", inventoryId);
                int activeIssues = Convert.ToInt32(ConnectionHelper.ExecuteScalar(checkSql, checkParam));

                if (activeIssues > 0)
                {
                    DialogResult result = MessageBox.Show(
                        $"Инвентарь выдан {activeIssues} раз(а) и не возвращен. Сначала верните инвентарь, затем списывайте.",
                        "Невозможно списать",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка проверки выдач: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show(
                $"Вы уверены, что хотите списать инвентарь '{txtName.Text}'?",
                "Подтверждение списания",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes)
            {
                try
                {
                    string sql = "DELETE FROM Инвентарь WHERE id_инвентаря = @id";
                    SqlParameter param = new SqlParameter("@id", inventoryId);
                    int result = ConnectionHelper.ExecuteNonQuery(sql, param);

                    if (result > 0)
                    {
                        MessageBox.Show("Инвентарь списан успешно!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        this.DialogResult = DialogResult.OK;  // Устанавливаем результат
                        this.Close();  // Закрываем форму
                    }
                    else
                    {
                        MessageBox.Show("Ошибка при списании инвентаря", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
