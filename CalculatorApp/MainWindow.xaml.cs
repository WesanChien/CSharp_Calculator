using MySql.Data.MySqlClient;
using Mysqlx.Crud;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Navigation;
using System.Windows.Shapes;


namespace CalculatorApp
{
    /// <summary>
    /// MainWindow.xaml 的互動邏輯
    /// </summary>
    public partial class MainWindow : Window
    {
        double firstNumber = 0;
        string operation = "";
        bool isSecondNumber = false;
        string expression = "";
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Number_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (isSecondNumber)
            {
                isSecondNumber = false;
            }
            expression += btn.Content.ToString();
            ResOutput.Text = expression;
        }

        private void Operator_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            expression += btn.Content.ToString();
            ResOutput.Text = expression;
        }

        private void Equal_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var result = new System.Data.DataTable().Compute(expression, ""); //.Compute()回傳Object, 不可用double result

                DecOutput.Text = result.ToString();  // 顯示結果
                int.TryParse(result.ToString(), out int intResult); // TryParse 把 string result 轉 int 存到 intResult
                string binary = Convert.ToString(intResult, 2);
                BinOutput.Text = binary;
                PreOutput.Text = string.Join(" ", PostfixToPreorder(InfixToPostfix(expression))); // 把回傳list內容以一個空格接起來
                PostOutput.Text = string.Join(" ", InfixToPostfix(expression)); 
            }
            catch
            {
                DecOutput.Text = "錯誤";  // 無法解析或計算
            }
        }

        private void Clear_Click(object sender, RoutedEventArgs e)
        {
            ResOutput.Text = "";
            firstNumber = 0;
            operation = "";
            isSecondNumber = false;
            expression = "";
            PostOutput.Text = "";
            PreOutput.Text = "";
            DecOutput.Text = "";
            BinOutput.Text = "";
        }
        bool IsOperator(char c) => c == '+' || c == '-' || c == '*' || c == '/';

        int Precedence(char op)
        {
            if (op == '+' || op == '-') return 1;
            if (op == '*' || op == '/') return 2;
            return 0;
        }

        List<string> InfixToPostfix(string expr)
        {
            Stack<char> ops = new Stack<char>();
            List<string> output = new List<string>();

            for (int i = 0; i < expr.Length; i++)
            {
                char ch = expr[i];

                if (char.IsDigit(ch))
                {
                    string number = "";
                    while (i < expr.Length && char.IsDigit(expr[i]))
                    {
                        number += expr[i];
                        i++;
                    }
                    i--; //回退一位，已經跳到operator了，避免錯過
                    output.Add(number);
                }
                else if (IsOperator(ch))
                {
                    while (ops.Count > 0 && Precedence(ops.Peek()) >= Precedence(ch)) { // Stack有東西，就比較operator優先級
                        output.Add(ops.Pop().ToString());
                    }
                    ops.Push(ch);
                }
            }
            while (ops.Count > 0)
            {
                output.Add(ops.Pop().ToString());
            }
            return output;
        }
        List<string> PostfixToPreorder(List<string> postfix)
        {
            Stack<string> stack = new Stack<string>();

            foreach (var token in postfix)
            {
                if (IsOperator(token[0]) && token.Length == 1) // 也可IsOperator(token)，單純保險防呆
                {
                    string b = stack.Pop();
                    string a = stack.Pop();
                    string combined = token + " " + a + " " + b;
                    stack.Push(combined); // 35*變*35
                }
                else
                {
                    stack.Push(token);
                }
            }
            return new List<string> { stack.Pop() };
        }

        private void Insert_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string inorder = expression;
                var post = InfixToPostfix(inorder);
                var pre = PostfixToPreorder(post);

                var result = new System.Data.DataTable().Compute(inorder, "");
                double decimalResult = Convert.ToDouble(result);
                string binaryResult = Convert.ToString((int)decimalResult, 2);

                string connStr = "server=localhost;user=root;password=;database=calculatordb;";

                using (var conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    // 檢查是否已存在
                    string checkQuery = "SELECT COUNT(*) FROM expressions WHERE inorder_expr = @inorder";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@inorder", inorder);

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("這個存過了喔");
                            return;
                        }
                    }

                    // 執行插入
                    string sql = @"INSERT INTO expressions 
                  (inorder_expr, preorder_expr, postorder_expr, decimal_result, binary_result)
                   VALUES (@inorder, @pre, @post, @dec, @bin)";

                    using (var cmd = new MySqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@inorder", inorder);
                        cmd.Parameters.AddWithValue("@pre", string.Join(" ", pre));
                        cmd.Parameters.AddWithValue("@post", string.Join(" ", post));
                        cmd.Parameters.AddWithValue("@dec", decimalResult);
                        cmd.Parameters.AddWithValue("@bin", binaryResult);

                        cmd.ExecuteNonQuery();
                        MessageBox.Show("紀錄已儲存！");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("儲存錯誤：" + ex.Message);
            }
        }

        private void Query_Click(object sender, RoutedEventArgs e)
        {
            QueryWindow queryWindow = new QueryWindow();
            queryWindow.Show();
        }
    }
}
