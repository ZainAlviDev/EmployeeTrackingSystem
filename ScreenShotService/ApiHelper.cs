using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ScreenShotService.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace ScreenShotService
{
    public class ApiHelper
    {
        public async Task<Response> PublicCallApiAsyncPost(object model, string apiUrl)
        {
            try
            {
                using (var client = new HttpClient())
                {
                   
                    string json = JsonConvert.SerializeObject(model);

                    var request = new HttpRequestMessage(HttpMethod.Post, apiUrl)
                    {
                        Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                    };

                    var ApiResponse = await client.SendAsync(request);

                    if (ApiResponse.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var jsonData = ApiResponse.Content.ReadAsStringAsync().Result;
                        var ResponseData = JsonConvert.DeserializeObject<Response>(jsonData);
                        if (ResponseData != null)
                        {
                            return ResponseData;
                        }

                        else
                        {
                            return new Response
                            {
                                Success = false,
                                Data = null,

                            };
                        }
                    }

                    //else if(ApiData.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                    //{

                    //}
                    else
                    {
                        return new Response
                        {
                            Success = false,
                            Message = ApiResponse.StatusCode.ToString()
                        };
                    }
                }
            }
            catch (Exception ex)
            {
                throw;

            }
        }
        public async Task<ConfigData> PublicCallApiAsyncGet(string apiUrl,string Token)
        {
            try
            {

                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                    var request = new HttpRequestMessage(HttpMethod.Get, apiUrl);
                    HttpResponseMessage ApiResponse = await client.SendAsync(request);
                    if (ApiResponse.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var jsonData = ApiResponse.Content.ReadAsStringAsync().Result;
                        var ResponseData = JsonConvert.DeserializeObject<ConfigData>(jsonData);
                        return ResponseData;
                    }
                    else
                    {
                        throw new Exception($"Error calling API: {ApiResponse.StatusCode}");
                    }

                }
            }
            catch (Exception ex)
            {
                throw;

            }
        }
        public async Task<bool> PublicCallApiAsyncPostAsync(object model, string apiUrl ,string Token)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Token);
                    string json = JsonConvert.SerializeObject(model);

                    var request = new HttpRequestMessage(HttpMethod.Post, apiUrl)
                    {
                        Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                    };

                    var ApiResponse = await client.SendAsync(request);

                    if (ApiResponse.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var jsonData = ApiResponse.Content.ReadAsStringAsync().Result;
                        var ResponseData = JsonConvert.DeserializeObject<bool>(jsonData);
                        return ResponseData;
                    }
                    else
                    {
                        throw new Exception($"Error calling API: {ApiResponse.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                throw;

            }
        }
        public async Task<bool> PublicCallApiAsyncPostAsync<T>(List<T> modelList, string apiUrl, string token)
        {
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
                    string json = JsonConvert.SerializeObject(modelList); 

                    var request = new HttpRequestMessage(HttpMethod.Post, apiUrl)
                    {
                        Content = new StringContent(json, System.Text.Encoding.UTF8, "application/json")
                    };

                    var apiResponse = await client.SendAsync(request);

                    if (apiResponse.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        var jsonData = await apiResponse.Content.ReadAsStringAsync();
                        var responseData = JsonConvert.DeserializeObject<bool>(jsonData);
                        return responseData;
                    }
                    else if (apiResponse.StatusCode == System.Net.HttpStatusCode.BadRequest)
                    {
                        var errorDetails = await apiResponse.Content.ReadAsStringAsync();
                        throw new Exception($"BadRequest: {errorDetails}");
                    }
                    else
                    {
                        throw new Exception($"Error calling API: {apiResponse.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                
                throw new Exception("An error occurred while calling the API.", ex);
            }
        }

    }
}
