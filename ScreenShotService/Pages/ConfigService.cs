using Microsoft.Extensions.Configuration;
using ScreenShotService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScreenShotService.Pages
{
    public class ConfigService
    {
        private System.Threading.Timer _screenshotTimer;
        private System.Threading.Timer _updateTimer;
        ConfigData _currentConfig = new ConfigData();
        ScreenShot screenShot = new ScreenShot();
        private string JwtToken;
        private static int _timespan;

        public async void Screen_Shot(ApiHelper apiHelper, IConfiguration _configuration, int StaffId, bool Status, string Token)
        {

            var apiurl = _configuration.GetSection("ApiUrl:ConfigurationUrl").Value;
            JwtToken = Token;
            apiurl = $"{apiurl}?StaffId={StaffId}";
            try
            {
                if (Status)
                {
                    var _currentConfig = await apiHelper.PublicCallApiAsyncGet(apiurl, Token);
                    if (_currentConfig != null)
                    {
                        var _userId = _currentConfig.StaffId.ToString();

                        _timespan = (int)(1000 * 60 * _currentConfig.TimeInterval);


                        _screenshotTimer = new Timer(async _ => await screenShot.CaptureScreenShot(_currentConfig, _configuration, apiHelper ,Token), null, 0, _timespan);
                    }
                    _updateTimer = new Timer(async _ => await CheckForUpdates(_configuration, apiHelper, StaffId), null, 0, 300000);

                }
                else
                {
                    _screenshotTimer?.Change(Timeout.Infinite, 0);
                    _updateTimer?.Change(Timeout.Infinite, 0);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        private async Task CheckForUpdates(IConfiguration _configuration, ApiHelper apiHelper, int StaffId)
        {
            try
            {
                var apiurl = _configuration.GetSection("ApiUrl:ConfigurationUrl").Value;

                apiurl = $"{apiurl}?StaffId={StaffId}";
                var newConfig = await apiHelper.PublicCallApiAsyncGet(apiurl, JwtToken);

                if (newConfig != null && newConfig.Isenable != false)
                {
                    _currentConfig = newConfig;

                    int newTimespan = (int)(1000 * 60 * _currentConfig.TimeInterval);

                    if (_timespan == newTimespan)
                    {
                        _screenshotTimer?.Change(Timeout.Infinite, 0);

                        _timespan = newTimespan;


                        _screenshotTimer = new Timer(async _ => await screenShot.CaptureScreenShot(_currentConfig, _configuration, apiHelper,JwtToken), null, 0, _timespan);
                    }
                    _timespan = (int)(1000 * 60 * _currentConfig.TimeInterval);

                }
                else if (newConfig != null && newConfig.Isenable == false)
                {

                    _screenshotTimer?.Change(Timeout.Infinite, 0);

                    _currentConfig = new ConfigData();
                }
                else if (newConfig == null)
                {


                    _screenshotTimer?.Change(Timeout.Infinite, 0);
                    _currentConfig = new ConfigData();
                }
            }
            catch (Exception ex)
            {
                throw;

            }

        }
        //while (true)
        //{
        //    var apiResponse = await _apiHelper.PublicCallApiAsyncGet(apiurl);
        //    if (apiResponse != null && apiResponse.Isenable != false)
        //    {
        //        while (apiResponse.Isenable)
        //        {
        //            ScreenShot screenShot = new ScreenShot();
        //            await screenShot.CaptureScreenShot(apiResponse);


        //        }

        //    }
        //    await Task.Delay(TimeSpan.FromMinutes(5));
        //}
    }
}
