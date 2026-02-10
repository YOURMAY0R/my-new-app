using MyNewApp.Helpers;
using MyNewApp.Models;
using MyNewApp.Properties;
using Flurl;
using Flurl.Http;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Dynamic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using JsonSerializer = System.Text.Json.JsonSerializer;
using Path = System.IO.Path;
using MyNewApp.Controls;
using SystemFilesManagementInterface.Models;

namespace MyNewApp.Services
{
    public class ApiService
    {
        private string api_endpoint;
        private string branch_code;
        private string _apiUrl;
        private Logger logger = new Logger();
        private static readonly IFlurlClient sharedClient = new FlurlClient(Properties.Settings.Default.ApiUrl);

        public ApiService()
        {
            _apiUrl = Settings.Default.ApiUrl;
            api_endpoint = Properties.Settings.Default.ApiUrl;
        }

        public class ValidationErrorResponse
        {
            [JsonProperty("message")]
            public string Message { get; set; }

            [JsonProperty("errors")]
            public Dictionary<string, List<string>> Errors { get; set; }
        }

        private string NormalizeEndpoint(string endpoint)
        {
            if (string.IsNullOrWhiteSpace(endpoint))
                return endpoint;

            endpoint = endpoint.TrimStart('/');

            if (endpoint.StartsWith("admin/", StringComparison.OrdinalIgnoreCase))
                return endpoint;

            return "admin/" + endpoint;
        }


        public async Task<bool> RegisterLicense(string accessPass, string branchCode, string licenseKey)
        {
            return true;
        }

        public async Task<AuthModel> LoginAsync(object data)
        {
            try
            {
                var response = await _apiUrl
                    .AppendPathSegment("admin/login")
                    .WithHeader("Accept", "application/json")
                    .WithHeader("Content-Type", "application/json")
                    .PostJsonAsync(data);

                if (response.StatusCode == 200)
                {
                    var auth = await response.GetJsonAsync<AuthModel>();
                    return auth;
                }

                return new AuthModel();
            }
            catch (FlurlHttpException ex)
            {
                if (ex.Call.Response != null)
                {
                    var errorBody = await ex.GetResponseStringAsync();
                    var error = JsonConvert.DeserializeObject<ErrorModel>(errorBody);

                    await DialogService.ShowErrorAsync(error.Message, error.ErrorCode);
                }

                return new AuthModel();
            }
        }

        public async Task<OtpService.OtpVerifyResponse> VerifyOtpAsync(object data)
        {
            try
            {
                var response = await _apiUrl
                    .AppendPathSegment("admin/verify-otp")
                    .WithHeader("Accept", "application/json")
                    .PostJsonAsync(data);

                return await response.GetJsonAsync<OtpService.OtpVerifyResponse>();
            }
            catch (FlurlHttpException ex)
            {
                var body = await ex.GetResponseStringAsync();
                Console.WriteLine(body);
                ApiErrorHandler.HandleAsync(ex, "OTP Verification").Wait();
                return null;
            }
        }

        public async Task<dynamic> ChangePasswordWithOtpAsync(string otpToken, string oldPassword, string newPassword)
        {
            var data = new
            {
                otp_token = otpToken,
                old_password = oldPassword,
                new_password = newPassword,
                new_password_confirmation = newPassword
            };

            return await PostToEndpointAsync(data, "admin/change-password-with-otp");
        }

        public async Task<ExpandoObject> PostToEndpointAsync(object data, string endpoint)
        {
            dynamic resultObj = new ExpandoObject();
            string normalized = NormalizeEndpoint(endpoint);

            try
            {
                IFlurlResponse response = await Properties.Settings.Default.ApiUrl
                    .AppendPathSegment(normalized)
                    .WithOAuthBearerToken(Properties.Settings.Default.AccessToken)
                    .WithHeader("Accept", "application/json")
                    .SendJsonAsync(HttpMethod.Post, data);

                if ((int)response.StatusCode == 200 || (int)response.StatusCode == 201)
                {
                    var responseData = await response.GetJsonAsync<ExpandoObject>();
                    resultObj.success = true;
                    resultObj.data = responseData;
                }
                else
                {
                    resultObj.success = false;
                }
            }
            catch (FlurlHttpException ex)
            {
                if (ex.Call.Response != null && ex.Call.Response.StatusCode == 422)
                {
                    var errorJson = await ex.GetResponseStringAsync();

                    // Deserialize to a dictionary
                    var errorResponse = JsonConvert.DeserializeObject<ValidationErrorResponse>(errorJson);

                    resultObj.success = false;
                    resultObj.message = errorResponse.Message;
                    resultObj.errors = errorResponse.Errors;

                    await ApiErrorHandler.HandleAsync(ex, "Save");
                }
                else
                {
                    resultObj.success = false;
                    resultObj.message = ex.Message;
                }
            }

            return resultObj;
        }
        public async Task<ExpandoObject> PostMultipartToEndpointAsync(object data, Dictionary<string, IEnumerable<string>> filesByField, string endpoint)
        {
            dynamic resultObj = new ExpandoObject();
            string normalized = NormalizeEndpoint(endpoint);

            try
            {
                var content = new MultipartFormDataContent();

                // Add JSON fields as string content
                var properties = data.GetType().GetProperties();
                foreach (var prop in properties)
                {
                    var val = prop.GetValue(data)?.ToString() ?? "";
                    content.Add(new StringContent(val), prop.Name);
                }

                // Add files per field name dynamically
                foreach (var kvp in filesByField)
                {
                    string fieldName = kvp.Key;            // e.g. "issue_attachments[]"
                    IEnumerable<string> filePaths = kvp.Value;

                    foreach (var filePath in filePaths)
                    {
                        if (File.Exists(filePath))
                        {
                            var stream = File.OpenRead(filePath);
                            var fileContent = new StreamContent(stream);
                            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

                            content.Add(fileContent, fieldName, Path.GetFileName(filePath));
                        }
                    }
                }

                IFlurlResponse response = await Properties.Settings.Default.ApiUrl
                    .AppendPathSegment(normalized)
                    .WithOAuthBearerToken(Properties.Settings.Default.AccessToken)
                    .WithHeader("Accept", "application/json")
                    .SendAsync(HttpMethod.Post, content);

                if (response.StatusCode == 201)
                {
                    var responseData = await response.GetJsonAsync<ExpandoObject>();
                    resultObj.success = true;
                    resultObj.data = responseData;
                }
                else
                {
                    resultObj.success = false;
                }
            }
            catch (FlurlHttpException ex)
            {
                if (ex.Call.Response != null && ex.Call.Response.StatusCode == 422)
                {
                    var errorJson = await ex.GetResponseStringAsync();

                    var errorResponse = JsonConvert.DeserializeObject<ValidationErrorResponse>(errorJson);

                    List<string> errors = new List<string>();

                    if (errorResponse?.Errors != null)
                    {
                        foreach (var fieldErrors in errorResponse.Errors.Values)
                        {
                            errors.AddRange(fieldErrors);
                        }
                    }

                    resultObj.success = false;
                    resultObj.message = errorResponse?.Message ?? "Validation failed.";
                    resultObj.errors = errors; // detailed field errors
                }
                else
                {
                    resultObj.success = false;
                    resultObj.message = ex.Message;
                    resultObj.errors = new List<string> { ex.Message };
                }
            }

            return resultObj;
        }

        public async Task<ExpandoObject> PutToEndpointAsync(string endpoint, int? id = null, object data = null)
        {
            dynamic resultObj = new ExpandoObject();
            string normalized = NormalizeEndpoint(endpoint);

            try
            {
                var request = Properties.Settings.Default.ApiUrl
                    .AppendPathSegment(normalized)
                    .AppendPathSegment(id)
                    .WithOAuthBearerToken(Properties.Settings.Default.AccessToken)
                    .WithHeader("Accept", "application/json");

                IFlurlResponse response = await request.SendJsonAsync(HttpMethod.Put, data);

                if (response.StatusCode is 200 or 204)
                {
                    resultObj.success = true;
                    resultObj.data = response.StatusCode == 200
                        ? await response.GetJsonAsync<ExpandoObject>()
                        : null;
                }
                else
                {
                    resultObj.success = false;
                    resultObj.data = null;
                }
            }
            catch (FlurlHttpException ex)
            {
                var logData = new
                {
                    ex.Message,
                    Function = "ApiActions.PutToEndpointAsync()",
                    EndPoint = endpoint,
                    Id = id
                };
                logger.Log(logData, isError: true, ex.StackTrace);

                resultObj.success = false;
                resultObj.data = null;

                await ApiErrorHandler.HandleAsync(ex, "Update");
            }

            return resultObj;
        }

        public async Task<ExpandoObject> PutMultipartToEndpointAsync(object data, Dictionary<string, IEnumerable<string>> filesByField, string endpoint, int? id = null)
        {
            dynamic resultObj = new ExpandoObject();
            string normalized = NormalizeEndpoint(endpoint);

            try
            {
                var content = new MultipartFormDataContent();

                // Add _method=PUT for Laravel method spoofing
                content.Add(new StringContent("PUT"), "_method");

                // Add JSON fields as string content
                var properties = data.GetType().GetProperties();
                foreach (var prop in properties)
                {
                    var val = prop.GetValue(data)?.ToString() ?? "";
                    content.Add(new StringContent(val), prop.Name);
                }

                // Add files per field name dynamically
                foreach (var kvp in filesByField)
                {
                    string fieldName = kvp.Key;            // e.g. "issue_attachments_files[]"
                    IEnumerable<string> filePaths = kvp.Value;

                    foreach (var filePath in filePaths)
                    {
                        if (File.Exists(filePath))
                        {
                            var stream = File.OpenRead(filePath);
                            var fileContent = new StreamContent(stream);
                            fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");

                            content.Add(fileContent, fieldName, Path.GetFileName(filePath));
                        }
                    }
                }

                var request = Properties.Settings.Default.ApiUrl
                   .AppendPathSegment(normalized)
                   .AppendPathSegment(id)
                   .WithOAuthBearerToken(Properties.Settings.Default.AccessToken)
                   .WithHeader("Accept", "application/json");

                IFlurlResponse response = await request.SendAsync(HttpMethod.Post, content);

                if (response.StatusCode is 200 or 204)
                {
                    var responseData = response.StatusCode == 200
                        ? await response.GetJsonAsync<ExpandoObject>()
                        : null;

                    resultObj.success = true;
                    resultObj.data = responseData;
                }
                else
                {
                    resultObj.success = false;
                }
            }
            catch (Exception ex)
            {
                var logData = new
                {
                    ex.Message,
                    Function = "ApiActions.PutMultipartToEndpointAsync()",
                    EndPoint = endpoint,
                    Id = id
                };
                logger.Log(logData, isError: true, ex.StackTrace);

                resultObj.success = false;
            }

            return resultObj;
        }


        public async Task<ExpandoObject> GetListFromEndpointAsync(string endpoint, object query = null)
        {
            dynamic resultObj = new ExpandoObject();
            string normalized = NormalizeEndpoint(endpoint);
            resultObj.success = false; // default

            try
            {
                var request = Properties.Settings.Default.ApiUrl
                    .AppendPathSegment(normalized)
                    .WithOAuthBearerToken(Properties.Settings.Default.AccessToken);

                if (query != null)
                {
                    try
                    {
                        var queryParams = query.ToKeyValue();
                        request = request.SetQueryParams(queryParams);
                    }
                    catch (Exception ex)
                    {
                        logger.Log(new { Message = "Failed to build query params", Function = "ApiActions.GetListFromEndpointAsync()", EndPoint = endpoint }, true, ex.StackTrace);
                        return resultObj;
                    }
                }

                IFlurlResponse response;
                try
                {
                    response = await request.GetAsync();
                }
                catch (Exception ex)
                {
                    logger.Log(new { Message = "Request failed", Function = "ApiActions.GetListFromEndpointAsync()", EndPoint = endpoint }, true, ex.StackTrace);
                    return resultObj;
                }

                if (response.StatusCode == 200)
                {
                    try
                    {
                        // Try simple list response
                        var responseData = await response.GetJsonAsync<List<ExpandoObject>>();
                        resultObj.success = true;
                        resultObj.data = responseData;
                        return resultObj;
                    }
                    catch (Exception exList)
                    {
                        logger.Log(new { Message = "List deserialization failed, trying paginated", Function = "ApiActions.GetListFromEndpointAsync()", EndPoint = endpoint }, false, exList.StackTrace);

                        try
                        {
                            // Try paginated response
                            var paginated = await response.GetJsonAsync<ExpandoObject>();

                            if (paginated is IDictionary<string, object> dict && dict.TryGetValue("data", out var dataObj))
                            {
                                try
                                {
                                    var json = System.Text.Json.JsonSerializer.Serialize(dataObj);
                                    var list = System.Text.Json.JsonSerializer.Deserialize<List<ExpandoObject>>(json);

                                    if (list != null)
                                    {
                                        if (dict.ContainsKey("current_page") && dict.ContainsKey("last_page"))
                                        {
                                            try
                                            {
                                                var fullJson = System.Text.Json.JsonSerializer.Serialize(paginated);
                                                var paginatedModel = System.Text.Json.JsonSerializer.Deserialize<PaginatedModel<ExpandoObject>>(fullJson);

                                                resultObj.success = true;
                                                resultObj.data = paginatedModel;
                                            }
                                            catch (Exception exPageModel)
                                            {
                                                logger.Log(new { Message = "Paginated model deserialization failed", Function = "ApiActions.GetListFromEndpointAsync()", EndPoint = endpoint }, true, exPageModel.StackTrace);
                                            }
                                        }
                                        else
                                        {
                                            resultObj.success = true;
                                            resultObj.data = list;
                                        }
                                    }
                                }
                                catch (Exception exListDeserialize)
                                {
                                    logger.Log(new { Message = "Failed to deserialize list from paginated data", Function = "ApiActions.GetListFromEndpointAsync()", EndPoint = endpoint }, true, exListDeserialize.StackTrace);
                                }
                            }
                        }
                        catch (Exception exPaginated)
                        {
                            logger.Log(new { Message = "Failed to parse paginated response", Function = "ApiActions.GetListFromEndpointAsync()", EndPoint = endpoint }, true, exPaginated.StackTrace);
                        }
                    }
                }
                else
                {
                    logger.Log(new { Message = $"Unexpected status code {response.StatusCode}", Function = "ApiActions.GetListFromEndpointAsync()", EndPoint = endpoint }, false);
                }
            }
            catch (Exception ex)
            {
                var logData = new
                {
                    Message = ex.Message,
                    Function = "ApiActions.GetListFromEndpointAsync()",
                    EndPoint = endpoint
                };
                logger.Log(logData, isError: true, ex.StackTrace);
            }

            return resultObj;
        }

        public async Task<ExpandoObject> GetSingleFromEndpointAsync(string endpoint, int? id = null, object query = null)
         {
            dynamic resultObj = new ExpandoObject();
            string normalized = NormalizeEndpoint(endpoint);

            try
            {
                var request = Settings.Default.ApiUrl
                    .AppendPathSegment(normalized)
                    .AppendPathSegment(id)
                    .WithOAuthBearerToken(Settings.Default.AccessToken);

                var queryParams = query?.ToKeyValue() ?? new Dictionary<string, object>();

                if (queryParams.Count > 0)
                {
                    request = request.SetQueryParams(queryParams);
                }

                IFlurlResponse response = await request.GetAsync();

                if (response.StatusCode == 200)
                {
                    var responseData = await response.GetJsonAsync<ExpandoObject>();
                    resultObj.success = true;
                    resultObj.data = responseData;
                }
                else
                {
                    resultObj.success = false;
                    resultObj.data = null;
                }
            }
            catch (Exception ex)
            {
                var logData = new
                {
                    ex.Message,
                    Function = "ApiActions.GetSingleFromEndpointAsync()",
                    EndPoint = endpoint
                };
                logger.Log(logData, isError: true, ex.StackTrace);
                resultObj.success = false;
                resultObj.data = null;
            }

            return resultObj;
        }

        public class FileInfoResponse
        {
            public string path { get; set; }
            public string name { get; set; }
            public string url { get; set; }
        }     

    }
}
