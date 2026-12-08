// Title: Generate Australia Post barcode with custom height and save as PNG
// Description: Demonstrates how to create an Australia Post barcode (FCC 62) using Aspose.BarCode, set a specific bar height, and export the result to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to configure barcode parameters such as bar height and encoding table using the BarcodeGenerator class, a common task when integrating postal barcodes into applications. Developers often need to generate printable barcode images in various formats (PNG, JPEG, etc.) for shipping labels, invoices, and tracking systems.
// Prompt: Produce an Australia Post barcode with FCC 62, set BarHeight.Pixels 85, and export PNG.
// Tags: australia post, barcode generation, png, aspose.barcode, barheight, encodingtable

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates an Australia Post barcode (FCC 62),
/// customizes its bar height, and saves the image as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPostFCC62.png");

        // Create a BarcodeGenerator for the Australia Post symbology with the sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost, "6201234567ASPOSE"))
        {
            // Set the bar height to 85 pixels.
            generator.Parameters.Barcode.BarHeight.Pixels = 85f;

            // Use the CTable encoding for Australian Post barcodes.
            generator.Parameters.Barcode.AustralianPost.EncodingTable = CustomerInformationInterpretingType.CTable;

            // Save the generated barcode image as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}