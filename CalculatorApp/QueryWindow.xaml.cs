using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Data;
using MySql.Data.MySqlClient;

namespace CalculatorApp
{
    /// <summary>
    /// QueryWindow.xaml 的互動邏輯
    /// </summary>
    public partial class QueryWindow : Window
    {
        public QueryWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            string connStr = "server=localhost;user=root;password=;database=calculatordb;";
            string query = "SELECT * FROM expressions";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();
                    MySqlDataAdapter adapter = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    ExpressionsGrid.ItemsSource = dt.DefaultView;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("資料讀取失敗：" + ex.Message);
            }
        }
        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (ExpressionsGrid.SelectedItem != null)
            {
                // 將選到的那筆 row 轉型為 DataRowView
                DataRowView rowView = ExpressionsGrid.SelectedItem as DataRowView;
                if (rowView != null)
                {
                    string inorder = rowView["inorder_expr"].ToString();

                    // 刪除前確認
                    var result = MessageBox.Show($"確定要刪除這筆算式？\n{inorder}", "確認刪除", MessageBoxButton.YesNo);
                    if (result == MessageBoxResult.Yes)
                    {
                        try
                        {
                            string connStr = "server=localhost;user=root;password=;database=calculatordb;";
                            using (var conn = new MySqlConnection(connStr))
                            {
                                conn.Open();
                                string deleteQuery = "DELETE FROM expressions WHERE inorder_expr = @inorder";
                                using (var cmd = new MySqlCommand(deleteQuery, conn))
                                {
                                    cmd.Parameters.AddWithValue("@inorder", inorder);
                                    cmd.ExecuteNonQuery();
                                }
                            }
                            MessageBox.Show("已刪除該筆資料！");
                            LoadData(); // 刷新 DataGrid
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("刪除失敗：" + ex.Message);
                        }
                    }
                }
            }
            else
            {
                MessageBox.Show("請先選取一筆資料！");
            }
        }
    }
}
