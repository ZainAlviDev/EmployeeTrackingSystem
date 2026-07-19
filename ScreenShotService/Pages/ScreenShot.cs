using Microsoft.Extensions.Configuration;
using ScreenShotService.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Shapes;

namespace ScreenShotService.Pages
{
    public class ScreenShot
    {
        public async Task CaptureScreenShot(ConfigData configData, IConfiguration _configuration, ApiHelper apiHelper, string Token)
        {

            double screenLeft = SystemParameters.VirtualScreenLeft;
            double screenTop = SystemParameters.VirtualScreenTop;
            double screenWidth = SystemParameters.VirtualScreenWidth;
            double screenHeight = SystemParameters.VirtualScreenHeight;

            var Fname = DateTime.Now.ToString("yyyyMMdd");
            var folderName =configData.StaffId.ToString();
            using (Bitmap originalBitmap = new Bitmap((int)screenWidth, (int)screenHeight))
            {

                using (Graphics g = Graphics.FromImage(originalBitmap))
                {
                    g.CopyFromScreen((int)screenLeft, (int)screenTop, 0, 0, originalBitmap.Size);
                }


                using (Bitmap finalBitmap = new Bitmap(originalBitmap))
                {
                    string filename = configData.StaffId+"_" + DateTime.Now.ToString("ddMMyyyy_hhmmss") + ".png"; 

                 
                  //  var CompressedImage = await ResizeImage(finalBitmap);
                    await UploadImageToFtp(finalBitmap, configData.FtpUrl, configData.UserName, configData.Password, folderName, filename);
                    var apiURl = _configuration.GetSection("ApiUrl:StaffEventUrl").Value;
                    StaffEvent sr = new StaffEvent();
                    sr.FolderName = folderName;
                    sr.ImgName = filename;
                    sr.StaffId = configData.StaffId;
                    sr.EventDate = DateTime.Now;
                    await apiHelper.PublicCallApiAsyncPostAsync(sr, apiURl, Token);
                }
            }
        }
        public async Task<Bitmap> ResizeImage(Bitmap image)
        {

            int height = 400;
            double ratio = (double)height / image.Height;
            int newWidth = (int)(image.Width * ratio);
            int newHeight = (int)(image.Height * ratio);
            Bitmap newImage = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(newImage))
            {
                g.DrawImage(image, 0, 0, newWidth, newHeight);
            }
            image.Dispose();
            return newImage;
        }




        public async Task UploadImageToFtp(Bitmap bitmap, string ftpUrl, string ftpUsername, string ftpPassword, string folderName, string imageName)
        {
            try
            {

                using (MemoryStream ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Png);
                    byte[] imageBytes = ms.ToArray();
                    var folderPath = $"{ftpUrl}/{folderName}/";


                    CreateFtpDirectoryIfNotExists(folderPath, ftpUsername, ftpPassword);


                    var imageFtpPath = $"{folderPath}{imageName}";

                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(imageFtpPath);
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                    request.ContentLength = imageBytes.Length;
                    request.UsePassive = false;


                    using (Stream requestStream = request.GetRequestStream())
                    {
                        requestStream.Write(imageBytes, 0, imageBytes.Length);
                    }


                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                    {

                        Console.WriteLine($"Upload File Complete, status {response.StatusDescription}");
                    }
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error uploading file: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");

            }
        }



        public void CreateFtpDirectoryIfNotExists(string folderPath, string ftpUsername, string ftpPassword)
        {
            try
            {

                FtpWebRequest checkRequest = (FtpWebRequest)WebRequest.Create(folderPath);
                checkRequest.Method = WebRequestMethods.Ftp.ListDirectory;
                checkRequest.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                checkRequest.UsePassive = true;
                checkRequest.KeepAlive = false;

                using (var checkResponse = (FtpWebResponse)checkRequest.GetResponse())
                {

                    Console.WriteLine($"Directory exists, status {checkResponse.StatusDescription}");
                    return;
                }
            }
            catch (WebException ex)
            {

                FtpWebResponse response = (FtpWebResponse)ex.Response;

                if (response.StatusCode == FtpStatusCode.ActionNotTakenFileUnavailable)
                {
                    try
                    {

                        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(folderPath);
                        request.Method = WebRequestMethods.Ftp.MakeDirectory;
                        request.Credentials = new NetworkCredential(ftpUsername, ftpPassword);
                        request.UsePassive = true;
                        request.KeepAlive = false;

                        using (var createResponse = (FtpWebResponse)request.GetResponse())
                        {
                            Console.WriteLine($"Directory created, status {createResponse.StatusDescription}");
                        }
                    }
                    catch (WebException createEx)
                    {
                        Console.WriteLine($"Error creating directory: {createEx.Message}");
                    }
                }
                else
                {

                    Console.WriteLine($"Error checking directory: {ex.Message}");
                }
            }
        }


    }
}


