// Title: Generate DotCode barcode with auto mode, 7 rows, structured append, and reader initialization
// Description: Demonstrates how to create a DotCode barcode using Aspose.BarCode, configure auto encoding, set 7 rows, enable structured append (3 barcodes, ID 1), turn on reader initialization, and save the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator and its Parameters for DotCode symbology. It shows typical tasks such as setting X‑dimension, choosing encode mode, configuring rows, using Structured Append, and enabling reader initialization—common requirements when generating high‑density 2‑D barcodes for printing and scanning applications.
// Prompt: Create a BarcodeGenerator, Auto mode, rows 7, StructuredAppend 3/1, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, barcode, generation, auto, structuredappend, readerinitialization, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with specific settings and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Configures the barcode generator and writes the output file.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode.png");

        // Create a BarcodeGenerator for DotCode symbology with the text "Aspose".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Aspose"))
        {
            // Set the X-dimension (module size) to 10 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 10;

            // Use automatic encoding mode for DotCode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Configure the barcode to have 7 rows.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Set Structured Append parameters: total barcodes = 3, current barcode ID = 1.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 3;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1;

            // Enable reader initialization to embed initialization data.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}