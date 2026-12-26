using System;
//using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;
//using UnityEditor.Localization.Plugins.CSV;
using UnityEngine;

namespace Bakery.Translate
{
    [Serializable]
    public class GoogleSheetAPI
    {
        public string GoolgleSheetID;

        public int TimeOut = 10;

        public const string URLFormat =
            @"https://docs.google.com/spreadsheets/d/{0}/gviz/tq?tqx=out:csv&sheet={1}";

        public string URL(string sheetName) => string.Format(URLFormat, GoolgleSheetID, sheetName);

        public async void TestGoogleAccess()
        {
            CsvFile testResult = await DownloadCSV("");

            Debug.Log(testResult);
        }

        public async Task<CsvFile> DownloadCSV(string sheetName)
        {
            var webClient = new WebClient();

            Task<string> request;

            try
            {
                webClient.Encoding = System.Text.Encoding.UTF8;
                request = webClient.DownloadStringTaskAsync(URL(sheetName));
            }
            catch (WebException)
            {
                throw new Exception($"Bad URL '{URL(sheetName)}'");
            }
            float startTime = Time.time;
            Debug.Log($"Dowloading Csv sheet {sheetName}");
            while (!request.IsCompleted)
            {
                await Task.Delay(100);
                Debug.Log(".");
                if (Time.time - startTime > TimeOut)
                {
                    Debug.LogWarning("Request Timed Out");
                    return null;
                }
            }

            try
            {
                CsvFile csv = new() { Raw = request.Result };

                request.Dispose();
                webClient.Dispose();

                return csv;
            }
            catch (Exception e)
            {
                Debug.LogWarning(e.Message);
                throw new Exception($"CSV line parsing failed");
            }
        }
    }
}
