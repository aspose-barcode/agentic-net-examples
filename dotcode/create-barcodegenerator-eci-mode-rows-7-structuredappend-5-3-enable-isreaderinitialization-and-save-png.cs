// Title: Generate a DotCode barcode with ECI mode, 7 rows, Structured Append, and reader initialization
// Description: Demonstrates creating a DotCode barcode using Aspose.BarCode, configuring ECI encoding, row count, Structured Append parameters, enabling reader initialization, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing how to use the BarcodeGenerator class with DotCode symbology. It covers setting advanced properties such as ECI encoding, row configuration, Structured Append mode, and reader initialization—common tasks for developers needing precise control over barcode output for scanning and data transmission scenarios.
// Prompt: Create a BarcodeGenerator, ECI mode, rows 7, StructuredAppend 5/3, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, barcode generation, eci, structuredappend, png, aspose.barcode, barcodegenerator

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DotCode barcode with specific settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Configures the barcode generator and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputPath = "dotcode.png";

        // Create a BarcodeGenerator for DotCode symbology with the data "Sample".
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Set the X-dimension (module size) to 10 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Configure DotCode-specific settings.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI; // Use ECI encoding mode.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;   // Set ECI to UTF-8.
            generator.Parameters.Barcode.DotCode.Rows = 7;                        // Use 7 rows.

            // Set Structured Append parameters: total barcodes = 5, current barcode ID = 3.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 5;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 3;

            // Enable reader initialization to embed initialization data.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}