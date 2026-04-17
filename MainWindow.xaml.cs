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

namespace AsyncWPF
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

        private async void Button_Click(object sender, RoutedEventArgs e)
        {
            string result = string.Empty;
            Task task = Task.Run(() =>
            {
                Console.WriteLine("Task is running...");
                for (int i = 0; i < 51; i++)
                {
                    result += i.ToString() + " ";
                }
                Console.WriteLine("Task completed.");
            });

            await task;
            MessageBox.Show(result);
        }

        private async void Button_Click_1(object sender, RoutedEventArgs e)
        {
            List<int> numbers = new List<int>();
            for (int i = 1; i <= 10000; i++)
            {
                Random rand = new Random();
                int randomNumber = rand.Next();
                numbers.Add(randomNumber);
            }

            Task<int> maxValue = Task.Run(() =>
            {
                Console.WriteLine("Finding max value...");
                int max = numbers.Max();
                Console.WriteLine($"Max value: {max}");
                return max;
            });

            int maxValueResult = await maxValue;


            Task<int> minValue = Task.Run(() =>
            {
                Console.WriteLine("Finding min value...");
                int min = numbers.Min();
                Console.WriteLine($"Min value: {min}");
                return min;
            });

            int minValueResult = await minValue;


            Task<double> AVG = Task.Run(() =>
            {
                Console.WriteLine("Finding AVG value...");
                double avg = numbers.Average();
                Console.WriteLine($"Max value: {avg}");
                return avg;
            });

            double avg = await AVG;

            MessageBox.Show($"Max: {maxValueResult}, Min: {minValueResult}, AVG: {avg}");
        }
    }
}