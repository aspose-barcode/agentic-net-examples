// Title: Generate PDF417 Barcode in Binary Mode with 9 Columns and Reader Initialization
// Description: Demonstrates how to create a PDF417 barcode in binary encoding, set the column count to nine, enable reader initialization, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class and its Pdf417 parameters to configure encoding mode, column layout, and reader‑initialization settings. Typical use cases include generating machine‑readable PDF417 barcodes for documents, tickets, or packaging where binary data and specific layout are required. Developers often need to customize these parameters to meet standards and improve scanner reliability.
// Prompt: Create a BarcodeGenerator, set Binary mode, columns 9, enable IsReaderInitialization, and save PNG.
// Tags: pdf417, binary, columns, readerinitialization, barcode generation, png, aspnet, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode using binary encoding,
/// configures specific layout parameters, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Pdf417Binary.png");

        // Create a BarcodeGenerator for PDF417 symbology with the sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.Pdf417, "SampleData"))
        {
            // Set the PDF417 encoding mode to Binary.
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Binary;

            // Define the number of columns in the barcode matrix.
            generator.Parameters.Barcode.Pdf417.Columns = 9;

            // Enable reader initialization to improve scanner detection.
            generator.Parameters.Barcode.Pdf417.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}