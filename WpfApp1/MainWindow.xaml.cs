using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        
        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            var sb = new StringBuilder();
            foreach (char c in InputBox.Text)
                if (!char.IsWhiteSpace(c)) 
                    sb.Append(c);

            var snum1 = new StringBuilder();
            var snum2 = new StringBuilder();

            for (int i = 0; i < sb.Length; i++)
            {
                int num1, num2, res;

                if (char.IsDigit(sb[i]))
                {
                    snum1.Append(sb[i]);
                }
                else
                {
                    if (sb[i] == '*' || sb[i] == '/')
                    {
                        char op = sb[i];             
                        i++;
                        while (i < sb.Length && char.IsDigit(sb[i]))  
                        {
                            snum2.Append(sb[i]);
                            i++;
                        }

                        num1 = int.Parse(snum1.ToString());
                        num2 = int.Parse(snum2.ToString());

                        if (op == '/')            
                        {
                            if (num2 == 0) { OutputBlock.Text = "Ошибка"; return; } 
                            res = num1 / num2;
                        }
                        else
                        {
                            res = num1 * num2;
                        }

                     
                        int lStart = i - (num2.ToString().Length) - 1 - (num1.ToString().Length);
                        int len = (num1.ToString().Length) + 1 + (num2.ToString().Length);
                        sb.Remove(lStart, len);
                        sb.Insert(lStart, res.ToString());

                        i = lStart + res.ToString().Length - 1; 

                        snum1.Clear();        
                        snum2.Clear();
                    }
                }
            }
            snum1.Clear();
            snum2.Clear();
            for (int i = 0; i < sb.Length; i++)
            {
                int num1, num2, res;

                if (char.IsDigit(sb[i]))
                {
                    snum1.Append(sb[i]);
                }
                else
                {
                    if (sb[i] == '+' || sb[i] == '-')
                    {
                        char op = sb[i];
                        i++;
                        while (i < sb.Length && char.IsDigit(sb[i]))
                        {
                            snum2.Append(sb[i]);
                            i++;
                        }

                        num1 = int.Parse(snum1.ToString());
                        num2 = int.Parse(snum2.ToString());

                        if (op == '+')
                        {
                            res = num1 + num2;
                        }
                        else
                        {
                            res = num1 - num2;
                        }

                        int lStart = i - (num2.ToString().Length) - 1 - (num1.ToString().Length);
                        int len = (num1.ToString().Length) + 1 + (num2.ToString().Length);
                        sb.Remove(lStart, len);
                        sb.Insert(lStart, res.ToString());

                        i = lStart + res.ToString().Length - 1;

                        snum1.Clear();
                        snum2.Clear();
                    }
                }
            }

            OutputBlock.Text = sb.ToString();
        }

    }
}