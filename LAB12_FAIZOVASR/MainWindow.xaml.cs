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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace LAB12_FAIZOVASR
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            bicycleRadio.Checked += TransportRadio_Checked;
            carRadio.Checked += TransportRadio_Checked;
            truckRadio.Checked += TransportRadio_Checked;
            UpdateInterface();
        }

        private void TransportRadio_Checked(object sender, RoutedEventArgs e)
        {
            UpdateInterface();
        }

        private void UpdateInterface()
        {

            if (bicycleRadio.IsChecked == true)
            {
                passengersLabel.Visibility = Visibility.Collapsed;
                passengersTextBox.Visibility = Visibility.Collapsed;
                fuelLabel.Visibility = Visibility.Collapsed;
                fuelTextBox.Visibility = Visibility.Collapsed;
                cargoLabel.Visibility = Visibility.Collapsed;
                cargoTextBox.Visibility = Visibility.Collapsed;

                               
                speedTextBox.Text = "";
                resultTextBox.Text = "";
                distanceTextBox.Text = "";
            }
            else if (carRadio.IsChecked == true)
            {
                passengersLabel.Visibility = Visibility.Visible;
                passengersTextBox.Visibility = Visibility.Visible;
                fuelLabel.Visibility = Visibility.Visible;
                fuelTextBox.Visibility = Visibility.Visible;
                cargoLabel.Visibility = Visibility.Collapsed;
                cargoTextBox.Visibility = Visibility.Collapsed;
                passengersTextBox.Text = "";
                fuelTextBox.Text = "";
                
                speedTextBox.Text = "";
                resultTextBox.Text = "";
                distanceTextBox.Text = "";
            }
            else if (truckRadio.IsChecked == true)
            {
                passengersLabel.Visibility = Visibility.Visible;
                passengersTextBox.Visibility = Visibility.Visible;
                fuelLabel.Visibility = Visibility.Visible;
                fuelTextBox.Visibility = Visibility.Visible;
                cargoLabel.Visibility = Visibility.Visible;
                cargoTextBox.Visibility = Visibility.Visible;
                passengersTextBox.Text = "";
                fuelTextBox.Text = "";
                cargoTextBox.Text = "";
                speedTextBox.Text = "";
                resultTextBox.Text = "";
                distanceTextBox.Text = "";
            }
        }

        private void CalculateButton_Click(object sender, RoutedEventArgs e)
        {
            if (distanceTextBox.Text == "" || speedTextBox.Text == "" ||
                (passengersTextBox.IsVisible && passengersTextBox.Text == "") ||
                (fuelTextBox.IsVisible && fuelTextBox.Text == "") ||
                (cargoTextBox.IsVisible && cargoTextBox.Text == ""))
            {
                MessageBox.Show("Заполните все поля!");
                return;
            }
            double distance = Convert.ToDouble(distanceTextBox.Text);
            double speed = Convert.ToDouble(speedTextBox.Text);

            if (bicycleRadio.IsChecked == true)
            {

                var bicycle = new Bicycle("Trek FX 2", speed, 1);
                double time = bicycle.CalculateTime(distance);
                double fuel = bicycle.CalculateFuel(distance);
                resultTextBox.Text = 
                                   $"Время: {time:F2} ч\n" +
                                   $"Расход: {fuel:F2} л\n" +
                                   $"{bicycle.GetInfo()}";
            }
            else if (carRadio.IsChecked == true)
            {
                int passengers = Convert.ToInt32(passengersTextBox.Text);
                double fuelConsumption = Convert.ToDouble(fuelTextBox.Text);
                var car = new Car("Hyundai i20", speed, passengers, fuelConsumption);
                double time = car.CalculateTime(distance);
                double fuel = car.CalculateFuel(distance);
                resultTextBox.Text = 
                                   $"Время: {time:F2} ч\n" +
                                   $"Расход: {fuel:F2} л\n" +
                                   $"{car.GetInfo()}";
            }
            else if (truckRadio.IsChecked == true)
            {
                int passengers = Convert.ToInt32(passengersTextBox.Text);
                double fuelConsumption = Convert.ToDouble(fuelTextBox.Text);
                double cargoWeight = Convert.ToDouble(cargoTextBox.Text);
                var truck = new Truck("Volvo FH16", speed, passengers, fuelConsumption, cargoWeight);
                double time = truck.CalculateTime(distance);
                double fuel = truck.CalculateFuel(distance);
                resultTextBox.Text = 
                                   $"Время: {time:F2} ч\n" +
                                   $"Расход: {fuel:F2} л\n" +
                                   $"{truck.GetInfo()}";
            }
        }

        private void TextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (!char.IsDigit(e.Text, 0) && e.Text != ".")
            {
                e.Handled = true;
            }
        }

        private void TextBox_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Space)
            {
                e.Handled = true;
            }
        }
    }
}
