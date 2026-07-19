using Microsoft.Extensions.Configuration;
using ScreenShotService.Models;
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
using System.Windows.Threading;

namespace ScreenShotService.Pages
{
    /// <summary>
    /// Interaction logic for ETSTimer.xaml
    /// </summary>
    public partial class ETSTimer : Window
    {
        private DispatcherTimer _timer;
        private TimeSpan _todayTimer;
        private TimeSpan _timeElapsed;
        private int TodayTotalTime;
        private ApiHelper _apiHelper;
        private IConfiguration _configuration;
        ConfigService configService = new ConfigService();
        public ETSTimer(ApiHelper apiHelper,IConfiguration Configuration)
        {
             InitializeComponent();
            _configuration = Configuration;
            _apiHelper = apiHelper; 
            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(1); 
            _timer.Tick += Timer_Tick;
            _timeElapsed = TimeSpan.Zero; 
        }
        private void MinimizeButton_Click(object sender, RoutedEventArgs e)
        {
            this.WindowState = WindowState.Minimized;
        }

      
        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }
        private void PlayButton_Click(object sender, RoutedEventArgs e)
        {
            if (Application.Current.Properties["StaffId"] is int id && Application.Current.Properties["Token"] is string Token)
            {
                bool status = true;
                if (_timer.IsEnabled)
                {

                 
                    status = false;
                    configService.Screen_Shot(_apiHelper, _configuration, id, status,Token);

                    _todayTimer += _timeElapsed;
                    this.Today.Text = _todayTimer.ToString(@"hh\:mm\:ss");
                    _timer.Stop();

                }
                else
                {
                    status = true;
                    configService.Screen_Shot(_apiHelper, _configuration, id, status,Token);
                    _timeElapsed = TimeSpan.Zero;
                    _timer.Start();
                }
            }
        }
        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }
        private void Timer_Tick(object sender, EventArgs e)
        {
          
            _timeElapsed = _timeElapsed.Add(TimeSpan.FromSeconds(1));


            TimerDisplay.Text = _timeElapsed.ToString(@"hh\:mm\:ss");
        }
    }
}

