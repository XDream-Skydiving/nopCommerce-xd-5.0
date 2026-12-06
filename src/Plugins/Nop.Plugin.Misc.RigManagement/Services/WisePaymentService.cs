using Azure;
using DocumentFormat.OpenXml.Math;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;
using Nop.Core;
using Nop.Core.Domain.Logging;
using Nop.Core.Infrastructure;
using Nop.Plugin.Misc.RigManagement.Domain;
using Nop.Plugin.Misc.RigManagement.Entities.RentalsApi;
using Nop.Plugin.Misc.RigManagement.Models.Payments;
using Nop.Services.Logging;
//using StackExchange.Profiling.Internal;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Security.Cryptography;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.WebRequestMethods;

namespace Nop.Plugin.Misc.RigManagement.Services
{
    public class WisePaymentService : IWisePaymentService
    {
        //TODO: maake this automatically choose the right credentials based on live vs testing
        public static readonly string wiseUrl = "https://api.wise.com/";
        public static readonly Int64 wiseProfileId = 23928535; //Symbi
        public static readonly string wiseApiKey = "Bearer 09475f17-9588-4f25-9729-6aae9b49f79d";

        public static string privateKeyPath = "App_Data/private.txt";

        //public static readonly string wiseUrl = "https://api.sandbox.transferwise.tech/";
        //public static readonly int wiseProfileId = 17260902; //Suzanne Unlimited 5358
        //public static readonly string wiseApiKey = "Bearer 4f3d0a25-adcf-4d40-8af9-992fe96607a5";
        //user 6558654
        //quote c14c17f3-564d-477d-bf4a-bbac1114ad22

        private readonly ILogger _logger;
        private readonly INopFileProvider _fileProvider;
        //private readonly RSA _rsa;

        public WisePaymentService(ILogger logger,
            INopFileProvider fileProvider
            //RSA rsa
            )
        {
            _logger = logger;
            _fileProvider = fileProvider;
            //_rsa = rsa;
        }

        public virtual async Task<WiseQuote> GetQuote(double amount)
        {
            try
            {
                HttpClient client = new HttpClient();

                var req = new WiseQuoteRequest
                {
                    sourceCurrency = "GBP",
                    targetCurrency = "GBP",
                    targetAmount = amount,
                    preferredPayIn = "BALANCE"
                };

                client.DefaultRequestHeaders.Add(name: "Authorization", value: wiseApiKey);

                var jsonContent = new StringContent(JsonConvert.SerializeObject(req), Encoding.UTF8, "application/json");

                HttpResponseMessage result = await client.PostAsync($"{wiseUrl}/v3/profiles/{wiseProfileId}/quotes", jsonContent);

                if (result.IsSuccessStatusCode)
                {
                    var str = await result.Content.ReadAsStringAsync();

                    var obj = JsonConvert.DeserializeObject<WiseQuote>(str);

                    return obj;

                    //https://docs.wise.com/api-docs/api-reference/quote#create-authenticated
                }
                else
                {
                    await _logger.InsertLogAsync(LogLevel.Warning, $"Create quote http exception.", result.Content.ToString());
                }

            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Create quote exception.", ex.InnerException);
            }
            return null;
        }

        public virtual async Task<WiseTransfer> CreateTransfer(WiseQuote quote, Int64 recipientAccountId)
        {
            try
            {
                HttpClient client = new HttpClient();

                var trDetails = new WiseTransferRequest.Details
                {
                    reference = "Tilly Packing"
                };

                var req = new WiseTransferRequest
                {
                    targetAccount = recipientAccountId,
                    quoteUuid = quote.id,
                    customerTransactionId = Guid.NewGuid().ToString(),
                    details = trDetails
                };

                client.DefaultRequestHeaders.Add(name: "Authorization", value: wiseApiKey);

                var jsonContent = new StringContent(JsonConvert.SerializeObject(req), Encoding.UTF8, "application/json");

                HttpResponseMessage result = await client.PostAsync($"{wiseUrl}/v1/transfers", jsonContent);

                if (result.IsSuccessStatusCode)
                {
                    var str = await result.Content.ReadAsStringAsync();

                    WiseTransfer obj = JsonConvert.DeserializeObject<WiseTransfer>(str);

                    return obj;

                    //https://docs.wise.com/api-docs/api-reference/transfer
                }
                else
                {
                    var str = await result.Content.ReadAsStringAsync();
                    await _logger.InsertLogAsync(LogLevel.Warning, $"Create transfer http exception.", str);
                }

            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Create transfer exception.", ex.InnerException);
            }
            return null;
        }

        //https://docs.wise.com/api-docs/api-reference/transfer#fund
        //No longer supported 2025
        //https://docs.wise.com/api-docs/features/strong-customer-authentication-2fa/personal-token-sca
        //https://docs.wise.com/api-docs/features/strong-customer-authentication-2fa/sca-over-api
        [Obsolete]
        public virtual async Task<WiseTransferFund> FundTransfer(WiseTransfer transfer)
        {
            try
            {
                HttpClient client = new HttpClient();

                var req = new WiseTransferFundRequest
                {
                    type = "BALANCE"
                };

                client.DefaultRequestHeaders.Add(name: "Authorization", value: wiseApiKey);

                var jsonContent = new StringContent(JsonConvert.SerializeObject(req), Encoding.UTF8, "application/json");

                HttpResponseMessage result = await client.PostAsync($"{wiseUrl}/v3/profiles/{wiseProfileId}/transfers/{transfer.id}/payments", jsonContent);

                if (result.IsSuccessStatusCode)
                {
                    var str = await result.Content.ReadAsStringAsync();

                    WiseTransferFund obj = JsonConvert.DeserializeObject<WiseTransferFund>(str);

                    return obj;
                }
                else if (result.StatusCode == HttpStatusCode.Forbidden)
                {
                    if (result.Headers.TryGetValues("x-2fa-approval", out var header2fa))
                    {
                        var header = header2fa.FirstOrDefault();

                        var scaResult = handleSCA(header);

                        client.DefaultRequestHeaders.Add(name: "x-2fa-approval", value: header);

                        client.DefaultRequestHeaders.Add(name: "X-Signature", value: scaResult);

                        result = await client.PostAsync($"{wiseUrl}/v3/profiles/{wiseProfileId}/transfers/{transfer.id}/payments", jsonContent);

                        await _logger.InsertLogAsync(LogLevel.Information, "2fa retry", result.Content.ToString());


                        if (result.IsSuccessStatusCode)
                        {
                            var str = await result.Content.ReadAsStringAsync();
                            await _logger.InsertLogAsync(LogLevel.Information, "fund trasnfer 2fa response string", str);

                            WiseTransferFund obj = JsonConvert.DeserializeObject<WiseTransferFund>(str); //TODO: Think this is failing, Maybe cast to int balanceTransactionId?
                            //https://docs.wise.com/api-docs/api-reference/transfer#fund
                            //Set balanceTransactionId from WiseTransfer.reference?

                            return obj;
                        }

                    }
                }
                else
                {
                    await _logger.InsertLogAsync(LogLevel.Warning, $"Fund transfer http exception.", result.Content.ToString());
                }

            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Fund transfer exception.", ex.InnerException);
            }
            return null;
        }

        private string handleSCA(string oneTimeToken)
        {
            //https://docs.wise.com/api-docs/features/strong-customer-authentication-2fa/personal-token-sca

            var _rsa = RSA.Create();

            //var fullPath = _fileProvider.MapPath(privateKeyPath);

            string pemString = System.IO.File.ReadAllText(privateKeyPath);

            _logger.InsertLogAsync(LogLevel.Debug, "pem", pemString); //This writes the file contents correctly, so it's not a file path / file read error

            _rsa.ImportFromPem(pemString.ToCharArray());

            // Hashing the x-2fa-approval token with SHA-256.
            var hashedToken = SHA256.HashData(Encoding.UTF8.GetBytes(oneTimeToken));

            // Sign the hashed token with PKCS#1v15 padding
            byte[] signature = _rsa.SignHash(hashedToken, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);

            return Convert.ToBase64String(signature);
        }

        public virtual async Task<WiseRecipient> FindWiseRecipient(string email)
        {
            try
            {
                HttpClient client = new HttpClient();

                client.DefaultRequestHeaders.Add(name: "Authorization", value: wiseApiKey);

                HttpResponseMessage result = await client.GetAsync($"{wiseUrl}/v2/accounts?profileId={wiseProfileId}&size=999");

                if (result.IsSuccessStatusCode)
                {
                    var str = await result.Content.ReadAsStringAsync();

                    var obj = JsonConvert.DeserializeObject<WiseRecipientsResponse>(str);

                    if (obj != null)
                    {
                        var recipient = obj.content.Where(t => t.email?.Trim().ToLower() == email.Trim().ToLower()).FirstOrDefault();
                        if (recipient != null)
                        {
                            return recipient;
                        }
                    }

                    //https://docs.wise.com/api-docs/api-reference/recipient#list
                }
                else
                {
                    var str = await result.Content.ReadAsStringAsync();
                    await _logger.InsertLogAsync(LogLevel.Warning, $"Find recipient http exception.", str);
                }

            }
            catch (Exception ex)
            {
                await _logger.ErrorAsync($"Create quote exception.", ex.InnerException);
            }
            return null;
        }

    }


    //public virtual async Task<WiseRecipient> GetWiseRecipient(int wiseAccountId)
    //{
    //    try
    //    {
    //        HttpClient client = new HttpClient();

    //        var req = new WiseTransferRequest
    //        {
    //            sourceCurrency = "GBP",
    //            targetCurrency = "GBP",
    //            targetAmount = amount,
    //            preferredPayIn = "BALANCE"
    //        };

    //        client.DefaultRequestHeaders.Add(name: "Authorization", value: wiseApiKey);

    //        var jsonContent = new StringContent(JsonConvert.SerializeObject(req), Encoding.UTF8, "application/json");

    //        HttpResponseMessage result = await client.PostAsync($"{wiseUrl}/v1/transfers", jsonContent);

    //        if (result.IsSuccessStatusCode)
    //        {
    //            var str = await result.Content.ReadAsStringAsync();

    //            var obj = JsonConvert.DeserializeObject<WiseTransfer>(str);

    //            return obj;

    //            //https://docs.wise.com/api-docs/api-reference/transfer
    //        }

    //    }
    //    catch (Exception ex)
    //    {
    //        return new WiseQuote();
    //    }
    //    return new WiseQuote();
    //}

}
