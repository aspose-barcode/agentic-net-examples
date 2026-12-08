// Title: Generate GS1 DataMatrix barcode and output as byte array
// Description: Demonstrates creating a GS1 DataMatrix barcode with Aspose.BarCode, extracting its PNG byte array, and showing how it could be sent in an HTTP response.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.GS1DataMatrix, configuring barcode parameters, and saving the image to a memory stream. Developers building web services or APIs often need to generate barcodes on‑the‑fly and return the image bytes directly in HTTP responses, making this pattern a common building block for e‑commerce, inventory, and logistics applications.
// Prompt: Generate a GS1 DataMatrix barcode, retrieve its byte array, and send it via HTTP response.
// Tags: gs1, datamatrix, barcode, generation, bytearray, http, aspose.barcode

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode,
/// retrieves its PNG byte array, and demonstrates how the data could be sent in an HTTP response.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, extracts the byte array,
    /// and writes diagnostic information to the console.
    /// </summary>
    static void Main()
    {
        // Define the GS1 DataMatrix code text: (01) GTIN-14, (21) serial number
        string codeText = "(01)12345678901231(21)ASPOSE";

        // Generate the GS1 DataMatrix barcode and obtain its PNG byte array
        byte[] barcodeBytes;
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, codeText))
        {
            // Set the X-dimension (module size) to 8 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 8f;

            // Save the generated barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                barcodeBytes = ms.ToArray(); // Extract the byte array from the stream
            }
        }

        // In a real web application the byte array would be written directly to the HTTP response.
        // For demonstration, output its length and a Base64 representation to the console.
        Console.WriteLine($"Generated GS1 DataMatrix barcode byte array length: {barcodeBytes.Length}");
        string base64 = Convert.ToBase64String(barcodeBytes);
        Console.WriteLine("Base64 PNG data:");
        Console.WriteLine(base64);
    }
}