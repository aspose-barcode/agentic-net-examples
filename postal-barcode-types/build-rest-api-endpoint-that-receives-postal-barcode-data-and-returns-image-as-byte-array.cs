// Title: Generate Australia Post Postal Barcode as Byte Array
// Description: This example creates an Australia Post postal barcode image from raw data and returns the image as a byte array, suitable for embedding in web responses.
// Category-Description: Demonstrates Aspose.BarCode generation for postal symbologies, focusing on EncodeTypes.AustraliaPost and BarcodeGenerator. Typical scenarios include creating barcode images for REST APIs, document processing, or e‑commerce platforms where the image must be transmitted as binary data. Developers often need to configure dimensions, save to streams, and handle validation of input data.
// Prompt: Build a REST API endpoint that receives postal barcode data and returns the image as a byte array.
// Tags: barcode, australia post, postal, image, png, byte array, aspnet, rest api, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Provides a simple console demonstration of generating an Australia Post postal barcode
/// and returning the resulting image as a byte array.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the demonstration. Generates a barcode from sample data and
    /// writes information about the resulting byte array to the console.
    /// </summary>
    static void Main()
    {
        // Sample valid Australia Post postal barcode data:
        // FCC = 11, DPID = 00000000, no customer information (total 10 characters)
        string postalData = "1100000000";

        // Generate the barcode image and obtain it as a byte array.
        byte[] imageBytes = GeneratePostalBarcode(postalData);

        // Output the size of the generated image byte array.
        Console.WriteLine($"Generated barcode image byte array length: {imageBytes.Length}");

        // Optionally, display the first few bytes as a hex string for verification.
        Console.WriteLine("First 16 bytes: " + BitConverter.ToString(imageBytes, 0, Math.Min(16, imageBytes.Length)));
    }

    /// <summary>
    /// Generates an Australia Post postal barcode image from the supplied data
    /// and returns the image as a PNG-formatted byte array.
    /// </summary>
    /// <param name="data">The raw postal barcode data (minimum 10 characters for Australia Post).</param>
    /// <returns>Byte array containing the PNG image of the generated barcode.</returns>
    /// <exception cref="ArgumentException">Thrown when the input data is null, empty, or too short.</exception>
    static byte[] GeneratePostalBarcode(string data)
    {
        // Validate input.
        if (string.IsNullOrEmpty(data))
            throw new ArgumentException("Postal barcode data must not be null or empty.", nameof(data));

        // Validate length for Australia Post (minimum 10 characters).
        if (data.Length < 10)
            throw new ArgumentException("Postal barcode data must be at least 10 characters for Australia Post.", nameof(data));

        // Create a BarcodeGenerator for the Australia Post symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, data))
        {
            // Optional: set module (X) size in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Optional: set short bar height in points (relevant for postal barcodes).
            generator.Parameters.Barcode.Postal.ShortBarHeight.Point = 5f;

            // Save the generated barcode to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                // Return the stream contents as a byte array.
                return ms.ToArray();
            }
        }
    }
}