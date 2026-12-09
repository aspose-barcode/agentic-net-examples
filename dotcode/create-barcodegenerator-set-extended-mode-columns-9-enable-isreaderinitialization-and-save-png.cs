// Title: Generate PDF417 barcode with extended mode and reader initialization
// Description: Demonstrates creating a PDF417 barcode, configuring extended encoding, setting column count, enabling reader initialization, and saving as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator and Pdf417 parameters (Columns, IsReaderInitialization, EncodeMode) to produce customized barcodes. Typical use cases include encoding large data sets with PDF417, adjusting layout for scanning devices, and preparing image files for downstream processing. Developers often need to configure these settings to meet specific scanning requirements and output formats.
// Prompt: Create a BarcodeGenerator, set Extended mode, columns 9, enable IsReaderInitialization, and save PNG.
// Tags: pdf417, extended, columns, readerinitialization, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a PDF417 barcode with extended encoding,
/// a specific column count, and reader initialization enabled, then saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "Pdf417Extended.png");

        // Create a BarcodeGenerator for PDF417 with the sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Pdf417, "Sample"))
        {
            // Set the number of columns in the PDF417 barcode.
            generator.Parameters.Barcode.Pdf417.Columns = 9;

            // Enable reader initialization to embed initialization data.
            generator.Parameters.Barcode.Pdf417.IsReaderInitialization = true;

            // Use the extended encoding mode to support the full character set.
            generator.Parameters.Barcode.Pdf417.EncodeMode = Pdf417EncodeMode.Extended;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}