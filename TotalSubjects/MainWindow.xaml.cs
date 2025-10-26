using System;
using System.Windows;
using System.Windows.Controls;

namespace TotalSubjects
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double[] marks = new double[6];
                TextBox[] boxes = { txtSub1, txtSub2, txtSub3, txtSub4, txtSub5, txtSub6 };

                for (int i = 0; i < 6; i++)
                {
                    if (!double.TryParse(boxes[i].Text, out marks[i]) || marks[i] < 0 || marks[i] > 100)
                    {
                        MessageBox.Show($"Please enter a valid mark (0–100) for Subject {i + 1}.",
                                        "Invalid Input", MessageBoxButton.OK, MessageBoxImage.Warning);
                        boxes[i].Focus();
                        return;
                    }
                }

                double total = 0;
                foreach (var mark in marks)
                    total += mark;

                double average = total / 6.0;
                string grade = GetGrade(average);

                lblTotal.Text = $"{total}/600";
                lblAverage.Text = $"{average:F2}%";
                lblGrade.Text = grade;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Unexpected Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string GetGrade(double average)
        {
            throw new NotImplementedException();
        }
    }
}
