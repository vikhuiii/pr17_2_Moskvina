using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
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

namespace pr17_3_4_Moskvina
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }
        private string _countriesFile = "Countries.txt";


        private void BtnTask3A_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double[] numbers = ParseNumbers(txtNumbers.Text);
                if (numbers == null || numbers.Length == 0)
                {
                    txtResult3.Text = "Ошибка: Введите корректные числа!";
                    return;
                }

                var frequency = numbers
                    .GroupBy(n => n)
                    .Select(g => new { Number = g.Key, Count = g.Count() })
                    .OrderBy(x => x.Number)
                    .ToList();

                txtResult3.Text = "А) Частота встречаемости чисел:\n";
                txtResult3.Text += "Число\t\tЧастота\n";

                foreach (var item in frequency)
                {
                    txtResult3.Text += $"{item.Number.ToString("F2", CultureInfo.InvariantCulture)}\t\t{item.Count}\n";
                }

            }
            catch (Exception ex)
            {
                txtResult3.Text = $"Ошибка: {ex.Message}";
            }
        }

        private void BtnTask3B_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                double[] numbers = ParseNumbers(txtNumbers.Text);
                if (numbers == null || numbers.Length == 0)
                {
                    txtResult3.Text = "Ошибка: Введите корректные числа!";
                    return;
                }

                var frequency = numbers
                    .GroupBy(n => n)
                    .ToDictionary(g => g.Key, g => g.Count());

                var newArray = numbers
                    .Select(n => n * frequency[n])
                    .ToArray();

                txtResult3.Text = "Б) Новый массив (число * частота):\n";
                txtResult3.Text += "Исходное число\tЧастота\tНовое значение\n";

                for (int i = 0; i < numbers.Length; i++)
                {
                    txtResult3.Text += $"{numbers[i].ToString("F2", CultureInfo.InvariantCulture)}\t\t" +
                                     $"{frequency[numbers[i]]}\t\t" +
                                     $"{newArray[i].ToString("F2", CultureInfo.InvariantCulture)}\n";
                }

                txtResult3.Text += "\nНовый массив: ";
                txtResult3.Text += string.Join("; ", newArray.Select(n => n.ToString("F2", CultureInfo.InvariantCulture)));

            }
            catch (Exception ex)
            {
                txtResult3.Text = $"Ошибка: {ex.Message}";
            }
        }

        private double[] ParseNumbers(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return null;

            var parts = input.Split(new[] { ' ', ';' }, StringSplitOptions.RemoveEmptyEntries);
            var numbers = new List<double>();

            foreach (var part in parts)
            {
                string normalized = part.Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double number))
                {
                    numbers.Add(number);
                }
                else
                {
                    throw new Exception($"Некорректное число: {part}");
                }
            }

            return numbers.ToArray();
        }

        public class Country
        {
            public string Name { get; set; }
            public long Population { get; set; }

            public override string ToString()
            {
                return $"{Name,-20} {Population:N0}";
            }
        }

        private void CreateDefaultCountriesFile()
        {
            var defaultCountries = new List<string>
            {
                "Россия 146023195",
                "Сингапур 6058739",
                "США 335028178",
                "Франция 65790152",
                "Индия 1408044253",
                "Бразилия 215681045",
                "Египет 105838455"
            };
           
            if (!File.Exists(_countriesFile))
            {
                File.WriteAllLines(_countriesFile, defaultCountries);
            }
        }

        private List<Country> LoadCountriesFromFile()
        {
            var countries = new List<Country>();

            if (!File.Exists(_countriesFile))
            {
                CreateDefaultCountriesFile();
            }

            var lines = File.ReadAllLines(_countriesFile);

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                var match = Regex.Match(line, @"^([А-Яа-яA-Za-z\s]+?)\s+(\d[\d\s]*\d)$");
                if (match.Success)
                {
                    string name = match.Groups[1].Value.Trim();
                    string populationStr = Regex.Replace(match.Groups[2].Value, @"\s+", "");

                    if (long.TryParse(populationStr, out long population))
                    {
                        countries.Add(new Country { Name = name, Population = population });
                    }
                }
            }

            return countries;
        }

        private void BtnTask4_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!long.TryParse(txtPopulationThreshold.Text, out long threshold))
                {
                    MessageBox.Show("Введите корректное число для порога численности!",
                                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                var countries = LoadCountriesFromFile();

                if (!countries.Any())
                {
                    txtResult4.Text = "Ошибка: Нет данных о странах!";
                    return;
                }

                var filteredAndSorted = countries
                    .Where(c => c.Population > threshold) 
                    .OrderBy(c => c.Name.Length)        
                    .ThenBy(c => c.Name)             
                    .ToList();

                txtResult4.Text = $"Упорядоченный список стран, у которых численность больше {threshold:N0}:\n";
               
                if (filteredAndSorted.Any())
                {
                    foreach (var country in filteredAndSorted)
                    {
                        txtResult4.Text += $"{country}\n";
                    }

                }
                else
                {
                    txtResult4.Text += "Нет стран, удовлетворяющих условию.\n";
                }

               
            }
            catch (Exception ex)
            {
                txtResult4.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}
