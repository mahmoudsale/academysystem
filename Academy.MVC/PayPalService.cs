using Academy.Model;
using PayPalCheckoutSdk.Core;
using PayPalCheckoutSdk.Orders;

namespace Academy.MVC
{
    public class PayPalService
    {
        private readonly PayPalEnvironment _environment;
        private readonly PayPalHttpClient _client;
        private readonly ILogger<PayPalService> _logger;
        private readonly IConfiguration _configuration;


        string clientId = "";
        string clientSecret = "";
        string mode = "";
        string paypalUrl = "";

        public PayPalService(IConfiguration configuration, ILogger<PayPalService> logger)
        {
            _configuration = configuration;
            _logger = logger;

            clientId = _configuration["PayPal:ClientId"];
            clientSecret = _configuration["PayPal:ClientSecret"];
            mode = _configuration["PayPal:Mode"];
            paypalUrl = _configuration["PayPal:Url"];

            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
            {
                throw new InvalidOperationException("PayPal ClientId and ClientSecret must be configured.");
            }

            _environment = mode?.ToLower() == "live"
                ? new LiveEnvironment(clientId, clientSecret)
                : new SandboxEnvironment(clientId, clientSecret);

            _client = new PayPalHttpClient(_environment);
        }

        public async Task<PayPalCheckoutSdk.Orders.Order> CreateOrder(decimal amount, string currency = "USD", string invoiceId = null, string returnUrl = null, string cancelUrl = null)
        {
            try
            {
                amount = 1;
                var request = new OrdersCreateRequest();
                request.Prefer("return=representation");

                // Build request body with return/cancel URLs
                var orderRequest = new OrderRequest
                {
                    CheckoutPaymentIntent = "CAPTURE",
                    PurchaseUnits = new List<PurchaseUnitRequest>
                    {
                        new PurchaseUnitRequest
                        {
                            AmountWithBreakdown = new AmountWithBreakdown
                            {
                                CurrencyCode = currency,
                                Value = amount.ToString("F2")
                            },
                            InvoiceId = invoiceId
                        }
                    },
                    ApplicationContext = new ApplicationContext
                    {
                        ReturnUrl = returnUrl,   // PayPal redirects here after approval
                        CancelUrl = cancelUrl,   // PayPal redirects here if user cancels
                        BrandName = GlobalSiteSettings.Settings.AcademyName,
                        LandingPage = "BILLING",
                        UserAction = "PAY_NOW"
                    }
                };

                request.RequestBody(orderRequest);

                var response = await _client.Execute(request);
                var result = response.Result<PayPalCheckoutSdk.Orders.Order>();

                _logger.LogInformation($"PayPal order created: {result.Id}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PayPal order");
                throw;
            }
        }

        public async Task<PayPalCheckoutSdk.Orders.Order> CaptureOrder(string orderId)
        {
            try
            {
                var request = new OrdersCaptureRequest(orderId);
                request.RequestBody(new OrderActionRequest());

                var response = await _client.Execute(request);
                var result = response.Result<PayPalCheckoutSdk.Orders.Order>();

                _logger.LogInformation($"PayPal order captured: {result.Id}");
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error capturing PayPal order {orderId}");
                return null;
            }
        }

        public async Task<PayPalCheckoutSdk.Orders.Order> GetOrder(string orderId)
        {
            try
            {
                var request = new OrdersGetRequest(orderId);
                var response = await _client.Execute(request);
                return response.Result<PayPalCheckoutSdk.Orders.Order>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error getting PayPal order {orderId}");
                throw;
            }
        }

        private OrderRequest BuildOrderRequestBody(decimal amount, string currency, string invoiceId)
        {
            return new OrderRequest()
            {
                CheckoutPaymentIntent = "CAPTURE",
                PurchaseUnits = new List<PurchaseUnitRequest>()
                {
                    new PurchaseUnitRequest()
                    {
                        AmountWithBreakdown = new AmountWithBreakdown()
                        {
                            CurrencyCode = currency,
                            Value = amount.ToString("F2")
                        },
                        InvoiceId = invoiceId
                    }
                },
                ApplicationContext = new ApplicationContext()
                {
                    ReturnUrl = $"{_configuration["AppUrl"]}/Invoice/PayPalSuccess",
                    CancelUrl = $"{_configuration["AppUrl"]}/Invoice/PayPalCancel"
                }
            };
        }

        //public async Task<List<PaypalInvoices>> GetAllInvoices(int page = 1, int pageSize = 20, string status = null)
        //{
        //    try
        //    {
        //        var request = new GetInvoicesRequest(page, pageSize, status);
        //        var response = await _client.Execute(request);
        //        var result = await response.Result<JsonElement>();

        //        // PayPal returns invoices in "items" array
        //        var invoices = result.GetProperty("items").Deserialize<List<PaypalInvoices>>();
        //        return invoices;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw new Exception("Error fetching invoices from PayPal: " + ex.Message, ex);
        //    }
        //}



    }
}



//public async Task<string> CreateOrderAsync(CreateOrderRequest request)
//{
//    if (request == null || request.Amount <= 0)
//        throw new Exception("Invalid amount");

//    var accessToken = await GetPaypalAccessToken();

//    // 1️⃣ Prepare order body
//    var orderBody = new
//    {
//        intent = "CAPTURE",
//        purchase_units = new[]
//        {
//                new {
//                    amount = new {
//                        currency_code = "USD",
//                        value = request.Amount.ToString("F2")
//                    }
//                }
//            }
//    };

//    var json = JsonSerializer.Serialize(orderBody);

//    // 2️⃣ Prepare HTTP request
//    string url = $"{paypalUrl}/v2/checkout/orders";

//    var orderRequest = new HttpRequestMessage(HttpMethod.Post, url);
//    orderRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
//    orderRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

//    using var client = new HttpClient();
//    var orderResponse = await client.SendAsync(orderRequest);
//    var orderJson = await orderResponse.Content.ReadAsStringAsync();

//    // 3️⃣ If failed → throw exception
//    if (!orderResponse.IsSuccessStatusCode)
//        throw new Exception($"PayPal error: {orderJson}");

//    // 4️⃣ Return raw JSON (PayPal response)
//    return orderJson;
//}

//public async Task<string> CaptureOrderAsync(string orderId)
//{
//    var accessToken = await GetPaypalAccessToken();

//    string url = $"{paypalUrl}/v2/checkout/orders/{orderId}/capture";

//    var request = new HttpRequestMessage(HttpMethod.Post, url);
//    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
//    request.Content = new StringContent("{}", Encoding.UTF8, "application/json");

//    using var client = new HttpClient();
//    var response = await client.SendAsync(request);
//    var responseJson = await response.Content.ReadAsStringAsync();
//    var jsonResponse = JsonNode.Parse(responseJson);
//    if (!response.IsSuccessStatusCode)
//        throw new Exception($"PayPal Capture Error: {responseJson}");
//    if (responseJson != null)
//    {
//        string paypalOrderStatus = jsonResponse["status"]?.ToString() ?? "";
//        if (paypalOrderStatus == "COMPLETED")
//        {
//            return paypalOrderStatus;
//        }
//    }
//    return responseJson;
//}


//public async Task<string> GetPaypalAccessToken()
//{
//    string accessToken = "";
//    string url = paypalUrl + "/v1/oauth2/token"; // paypalUrl = https://api.sandbox.paypal.com/ أو live
//                                                 //var clientId = _configuration["PayPal:ClientId"];
//                                                 //var clientSecret = _configuration["PayPal:ClientSecret"];

//    using (var client = new HttpClient())
//    {
//        // 1️⃣ Encode credentials
//        var credentials = $"{clientId}:{clientSecret}";
//        var credentials64 = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(credentials));

//        client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Basic", credentials64);

//        var requestMessage = new HttpRequestMessage(HttpMethod.Post, url);
//        requestMessage.Content = new StringContent("grant_type=client_credentials", null, "application/x-www-form-urlencoded");
//        var httpResponse = await client.SendAsync(requestMessage);

//        if (httpResponse.IsSuccessStatusCode)
//        {
//            var json = httpResponse.Content.ReadAsStringAsync().Result;
//            // Deserialize JSON to get access_token
//            var data = System.Text.Json.JsonSerializer.Deserialize<Dictionary<string, object>>(json);
//            if (data != null && data.ContainsKey("access_token"))
//                accessToken = data["access_token"].ToString();
//        }
//    }

//    return accessToken;
//}