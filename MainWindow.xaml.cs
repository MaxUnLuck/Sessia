using System;
using System.Collections;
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

namespace UserInterfaceWatchSulemanov
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        public MainWindow()
        {
            InitializeComponent();

            Imitation.Instance();

            System.Windows.Threading.DispatcherTimer dispatcherTimer = new System.Windows.Threading.DispatcherTimer();
            dispatcherTimer.Tick += new EventHandler(dispatcherTimer_Tick);
            dispatcherTimer.Interval = new TimeSpan(0, 0, 0, 0, 10);
            dispatcherTimer.Start();
            TimeHHMM.Text = Imitation.GetTimeArduino();
            TimeDDMMYYYY.Text = Imitation.GetDateArduino();
        }

        int i = 0;

        public void UpdateList()
        {
            if (Model.listUpdate)
            {
                ListOfTimeStamps.Items.Clear();
                for (int i = 0; i < Model.GetTimeStampsText().Count; i++)
                {
                    ListOfTimeStamps.Items.Add("  " + Model.GetTimeStampsText()[i]);
                }
                Model.listUpdate = false;
            }
            if (Model.handInputTime)
            {
                i = Model.UpdateTime(i);
            }
        }

        public void ThemeUpdate()
        {
                LinearGradientBrush gradientBrush = new LinearGradientBrush();
                gradientBrush.StartPoint = new Point(0.5, 0);
                gradientBrush.EndPoint = new Point(0.5, 1);
                if (Model.DarkTheme)
                {
                    gradientBrush.GradientStops.Add(new GradientStop(
                        (Color)ColorConverter.ConvertFromString("#FF848B98"), 0.0));
                    gradientBrush.GradientStops.Add(new GradientStop(
                        (Color)ColorConverter.ConvertFromString("#FF545963"), 1.0));
                    BGList.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#686A75"));
                    BGFrame.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#686A75"));
                }
                else
                {
                    gradientBrush.GradientStops.Add(new GradientStop(
                        (Color)ColorConverter.ConvertFromString("#FFD2D9E4"), 0.0));
                    gradientBrush.GradientStops.Add(new GradientStop(
                        (Color)ColorConverter.ConvertFromString("#FFC0C2C4"), 1.0));
                    BGList.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0F2F6"));
                    BGFrame.Fill = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#F0F2F6"));
                }
                this.Background = gradientBrush;
        }

        private void dispatcherTimer_Tick(object sender, EventArgs e)
        {
            TimeHHMM.Text = Imitation.GetTimeArduino();
            TimeDDMMYYYY.Text = Imitation.GetDateArduino();

            UpdateList();
            ThemeUpdate();
        }

        private void BNMain_Click(object sender, RoutedEventArgs e)
        {
            PanelContent.Navigate(new Uri("FrameMain.xaml", UriKind.Relative));
        }

        private void MNSetting_Click(object sender, RoutedEventArgs e)
        {
            PanelContent.Navigate(new Uri("FrameSetting.xaml", UriKind.Relative));
        }

        private void BNArchive_Click(object sender, RoutedEventArgs e)
        {
            PanelContent.Navigate(new Uri("FrameArchive.xaml", UriKind.Relative));
        }

        private void BNAboutProgram_Click(object sender, RoutedEventArgs e)
        {
            PanelContent.Navigate(new Uri("FrameAboutProgram.xaml", UriKind.Relative));
        }

        private void UpdateSellection(object sender, SelectionChangedEventArgs e)
        {
            Model.indexSelection = ListOfTimeStamps.SelectedIndex;
        }
    }
}
