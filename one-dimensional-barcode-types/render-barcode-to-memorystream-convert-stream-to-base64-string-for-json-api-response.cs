// Title: Generate Code128 barcode and return Base64 PNG string
// Description: Demonstrates creating a Code128 barcode, saving it to a memory stream, and converting the image to a Base64 string suitable for JSON API responses.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes and BarCodeImageFormat to produce barcode images in memory. Developers often need to embed barcodes in web APIs or JSON payloads, requiring conversion to Base64. The key classes shown are BarcodeGenerator, EncodeTypes, BarCodeImageFormat, and standard .NET streams.
// Prompt: Render barcode to a MemoryStream, convert the stream to a Base64 string for JSON API response.
// Tags: code128, barcode, generation, base64, png, memorystream, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates barcode generation and Base64 conversion for API responses.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a Code128 barcode, saves it as PNG to a memory stream,
    /// converts the image to a Base64 string, and writes it to the console.
    /// </summary>
    static void Main(string[] args)
    {
        // Define the data to encode and the symbology type.
        string codeText = "12345678";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Create a BarcodeGenerator with the specified symbology and data.
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Use a MemoryStream to hold the generated PNG image in memory.
            using (MemoryStream ms = new MemoryStream())
            {
                // Save the barcode image to the memory stream in PNG format.
                generator.Save(ms, BarCodeImageFormat.Png);

                // Convert the image bytes to a Base64 string for JSON transmission.
                string base64 = Convert.ToBase64String(ms.ToArray());

                // Output the Base64 string.
                Console.WriteLine(base64);
            }
        }
    }
}