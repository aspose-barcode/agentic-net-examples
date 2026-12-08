// Title: Read barcode from remote image via network stream
// Description: Demonstrates downloading a barcode image from a URL and decoding it using Aspose.BarCode without saving the file locally.
// Category-Description: This example belongs to the Aspose.BarCode image recognition category, showing how to use BarCodeReader to process image data supplied through a stream. Typical use cases include reading barcodes from web services, cloud storage, or any remote source where persisting the image to disk is undesirable. Developers often need to work with HttpClient, MemoryStream, and the SetBarCodeImage method to feed image bytes directly into the recognition engine.
// Prompt: Provide a network stream to SetBarCodeImage for reading barcodes from remote image data without saving locally.
// Tags: barcode, recognition, httpclient, memorystream, setbarcodeimage, aspnet, aspose.barcode

using System;
using System.IO;
using System.Net.Http;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates reading a barcode from a remote image using a network stream.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Downloads a barcode image from a URL, feeds it to BarCodeReader via a stream, and outputs detected codes.
    /// </summary>
    static void Main()
    {
        // URL of the barcode image to download
        const string imageUrl = "https://example.com/barcode.png";

        // Create an HttpClient for sending the request
        using (var httpClient = new HttpClient())
        {
            HttpResponseMessage response;
            try
            {
                // Synchronously get the response (for simplicity in this example)
                response = httpClient.GetAsync(imageUrl).Result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to download image: {ex.Message}");
                return;
            }

            // Verify that the HTTP request succeeded
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine($"HTTP request failed with status code {response.StatusCode}");
                return;
            }

            // Obtain the response content as a stream
            using (var netStream = response.Content.ReadAsStreamAsync().Result)
            {
                // Copy the network stream into a MemoryStream for random access
                using (var memoryStream = new MemoryStream())
                {
                    netStream.CopyTo(memoryStream);

                    // Ensure the downloaded image is not empty
                    if (memoryStream.Length == 0)
                    {
                        Console.WriteLine("Downloaded image is empty.");
                        return;
                    }

                    // Reset position to the beginning before reading
                    memoryStream.Position = 0;

                    // Initialize the barcode reader
                    using (var reader = new BarCodeReader())
                    {
                        // Provide the image data via the memory stream
                        reader.SetBarCodeImage(memoryStream);

                        BarCodeResult[] results;
                        try
                        {
                            // Perform barcode detection
                            results = reader.ReadBarCodes();
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error during barcode reading: {ex.Message}");
                            return;
                        }

                        // Output the results
                        if (results.Length == 0)
                        {
                            Console.WriteLine("No barcodes detected.");
                        }
                        else
                        {
                            foreach (var result in results)
                            {
                                Console.WriteLine($"{result.CodeTypeName}: {result.CodeText}");
                            }
                        }
                    }
                }
            }
        }
    }
}