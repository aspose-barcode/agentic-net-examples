// Title: Generate a Micro PDF417 barcode with custom dimensions and Code128 emulation
// Description: Demonstrates creating a Micro PDF417 barcode with 4 columns, 44 rows, enabling Code128 emulation, and saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and Pdf417 parameters. Developers often need to customize barcode dimensions, enable specific emulation modes, and export barcodes to common image formats like PNG for integration into documents or applications.
// Prompt: Create a Micro PDF417 barcode with 4 columns, 44 rows, set IsCode128Emulation true, and save PNG.
// Tags: micro pdf417, barcode, generation, png, aspose.barcode, encode types, pdf417 parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Micro PDF417 barcode with specific layout settings
/// and saves it as a PNG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working folder.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "MicroPdf417.png");

        // The data to encode in the barcode.
        string codeText = "SampleDataForMicroPdf417";

        // Initialize the barcode generator with the MicroPdf417 symbology and the data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, codeText))
        {
            // Set the number of columns and rows for the PDF417 matrix.
            generator.Parameters.Barcode.Pdf417.Columns = 4;
            generator.Parameters.Barcode.Pdf417.Rows = 44;

            // Enable Code128 emulation mode for the barcode.
            generator.Parameters.Barcode.Pdf417.IsCode128Emulation = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine("Micro PDF417 barcode saved to: " + outputPath);
    }
}