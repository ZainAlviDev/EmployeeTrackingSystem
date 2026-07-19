using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using ScreenShotService.Models;
using ScreenShotService.Pages;
using System;
using System.Collections.Generic;
using System.Configuration.Internal;
using System.Linq;
using System.Net.Http;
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
using System.Windows.Shapes;

namespace ScreenShotService
{
    /// <summary>
    /// Interaction logic for Login.xaml
    /// </summary>
    public partial class Login : Window
    {
        private ApiHelper _apiHelper;
        private IConfiguration _configuration;
        private System.Threading.Timer _processDetilTimer;
        public Login(IConfiguration configuration, ApiHelper apiHelper)
        {
            InitializeComponent();
            _configuration = configuration;
            _apiHelper = apiHelper;
        }
      

        private void Window_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.LeftButton == MouseButtonState.Pressed)
                DragMove();
        }

        private void btnMinimize_Click(object sender, RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private void btnClose_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
       

        public void Reset()
        {
        
            textBoxEmail.Text = "";
            errormessage.Text = "";
            txtPass.Password = "";
           errormessage.Opacity = 0;   

        }
        public async void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            errormessage.Text = "";
            errormessage.Opacity = 0;
     
            if (textBoxEmail.Text.Length == 0)
            {
                errormessage.Text = "Enter an email !";
                errormessage.Opacity = 1;
                textBoxEmail.Focus();
            }
            else if (!Regex.IsMatch(textBoxEmail.Text, @"^[a-zA-Z][\w\.-]*[a-zA-Z0-9]@[a-zA-Z0-9][\w\.-]*[a-zA-Z0-9]\.[a-zA-Z][a-zA-Z\.]*[a-zA-Z]$"))
            {
                errormessage.Text = "Enter a valid email !";
                errormessage.Opacity = 1;
                textBoxEmail.Select(0, textBoxEmail.Text.Length);
                textBoxEmail.Focus();
            }
            else if (txtPass.Password.Length == 0) {
                Passworderrormessage.Text = "Enter Password !";
                Passworderrormessage.Opacity = 1;
                txtPass.Focus();
            }
            else
            {
                User user = new User();
                user.Password = txtPass.Password;
                user.UserName = textBoxEmail.Text;
                var apiurl = _configuration.GetSection("ApiUrl:LoginApi").Value;
                var  apiResponse =await _apiHelper.PublicCallApiAsyncPost(user, apiurl);
                if (apiResponse.Success == true ) {
                    Application.Current.Properties["StaffId"] = apiResponse.Data.StaffId;
                    Application.Current.Properties["Token"] = apiResponse.JWT;
                    _processDetilTimer = new Timer(async _ => await ProcessDetails.GetProcessDetails( _configuration, _apiHelper, apiResponse.JWT,apiResponse.Data.StaffId), null, 0, 30000);
                    ETSTimer eTSTimer = new ETSTimer(_apiHelper, _configuration);
                    eTSTimer.Show();    
                    this.Close();   
               
                }
                else
                {
                    MessageBox.Show("Invalid login. Please try again.");
                    Reset();
                }


            }

        }
        private bool _suspendChangeHandlers = false;
    }
}
