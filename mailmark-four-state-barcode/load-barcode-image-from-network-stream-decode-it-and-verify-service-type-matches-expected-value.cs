// Title: Decode a barcode from a network stream and verify its symbology
// Description: Demonstrates loading a barcode image via HTTP, decoding it with Aspose.BarCode, and checking that the detected symbology matches an expected type.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating how to use BarCodeReader with a stream source. It covers common tasks such as downloading an image, reading all supported barcode types, and validating the decoded symbology. Developers working with barcode scanning in web or networked environments often need to verify that a specific barcode format (e.g., QR, Code128) is present, making this pattern a typical use case.
// Prompt: Load a barcode image from a network stream, decode it, and verify service type matches expected value.
// Tags: barcode, decoding, network, http, qrcode, aspose.barcode, barcodereader, verification

using System;
using System.IO;
using System.Net.Http;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates loading a barcode image from a URL, decoding it, and verifying the detected barcode type.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Downloads the image, reads barcodes, and checks for the expected symbology.
    /// </summary>
    static void Main()
    {
        // URL of a barcode image (replace with a valid image URL if needed)
        string imageUrl = "https://raw.githubusercontent.com/aspose-barcode/Aspose.BarCode-for-.NET/master/Examples/Resources/qr.png";

        // Expected barcode type (service type) to verify against
        BaseDecodeType expectedDecodeType = DecodeType.QR;

        try
        {
            // Create an HttpClient to download the image data
            using (var httpClient = new HttpClient())
            {
                // Synchronously request the image content
                using (var response = httpClient.GetAsync(imageUrl).Result)
                {
                    // Throw if the HTTP request was not successful
                    response.EnsureSuccessStatusCode();

                    // Obtain the response stream containing the image bytes
                    using (var stream = response.Content.ReadAsStreamAsync().Result)
                    {
                        // Initialize the barcode reader to scan all supported types from the stream
                        using (var reader = new BarCodeReader(stream, DecodeType.AllSupportedTypes))
                        {
                            bool matchFound = false;

                            // Iterate through all detected barcodes in the image
                            foreach (BarCodeResult result in reader.ReadBarCodes())
                            {
                                Console.WriteLine($"CodeText: {result.CodeText}");
                                Console.WriteLine($"CodeType: {result.CodeType}");

                                // Compare the detected type with the expected type
                                if (result.CodeType == expectedDecodeType)
                                {
                                    Console.WriteLine("Service type matches expected value.");
                                    matchFound = true;
                                }
                                else
                                {
                                    Console.WriteLine($"Service type does NOT match expected ({expectedDecodeType}).");
                                }
                            }

                            // Inform the user if no matching barcode was found
                            if (!matchFound)
                            {
                                Console.WriteLine("No barcode with the expected service type was found.");
                            }
                        }
                    }
                }
            }
        }
        catch (Exception ex)
        {
            // Output any errors that occurred during processing
            Console.WriteLine($"Error processing barcode: {ex.Message}");
        }
    }
}