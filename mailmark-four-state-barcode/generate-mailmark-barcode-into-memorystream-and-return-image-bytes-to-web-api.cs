// Title: Generate Mailmark barcode and return image bytes
// Description: Demonstrates creating a Mailmark barcode using Aspose.BarCode, storing it in a MemoryStream, and obtaining the PNG image bytes for use in a web API.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode symbologies such as Mailmark. It showcases the use of ComplexBarcodeGenerator, MailmarkCodetext, and barcode parameter settings to produce image output. Developers building web services that need to generate barcode images on‑the‑fly can reference this pattern for creating PNG byte arrays without writing to disk.
// Prompt: Generate a Mailmark barcode into a MemoryStream and return image bytes to a web API.
// Tags: mailmark, barcode, generation, complexbarcode, png, memorystream, aspnet, aspnetcore, aspnet-webapi, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Example program that generates a Mailmark barcode, writes it to a memory stream,
/// and returns the resulting PNG image bytes. Suitable for integration into a web API.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a Mailmark barcode, saves it as PNG into a
    /// <see cref="MemoryStream"/>, and outputs the byte array length and Base64 string.
    /// </summary>
    static void Main()
    {
        // Initialize Mailmark codetext with required fields.
        var mailmark = new MailmarkCodetext
        {
            Format = 4,
            VersionID = 1,
            Class = "0",
            SupplychainID = 384224,
            ItemID = 16563762,
            DestinationPostCodePlusDPS = "EF61AH8T "
        };

        byte[] imageBytes;

        // Generate the barcode using ComplexBarcodeGenerator.
        using (var generator = new ComplexBarcodeGenerator(mailmark))
        {
            // Set barcode visual parameters (e.g., module size).
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the barcode image to a memory stream in PNG format.
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                imageBytes = ms.ToArray(); // Retrieve the byte array.
            }
        }

        // Output information for demonstration purposes.
        Console.WriteLine($"Generated Mailmark barcode image bytes: {imageBytes.Length}");
        Console.WriteLine(Convert.ToBase64String(imageBytes));
    }
}