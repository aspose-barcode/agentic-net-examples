// Title: Generate DotCode barcode with auto mode, 7 rows, and reader initialization flag
// Description: Demonstrates creating a DotCode barcode, configuring auto encoding, setting the number of rows, enabling the reader‑initialization flag, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with DotCode symbology. It covers setting EncodeTypes, adjusting DotCode parameters such as EncodeMode, Rows, and IsReaderInitialization, and exporting the barcode to a PNG file. Developers working with barcode creation, especially DotCode, often need to customize encoding modes and hardware‑reader settings before saving images for downstream processing.
// Prompt: Create a BarcodeGenerator, set Auto mode, rows 7, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, barcode, generation, png, aspose.barcode, encode, readerinitialization

using System;
using System.IO;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with specific settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");

        // Initialize the BarcodeGenerator with DotCode symbology and sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Set the encoding mode to Auto, allowing the library to choose the optimal mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Specify that the barcode should be rendered with 7 rows.
            generator.Parameters.Barcode.DotCode.Rows = 7;

            // Enable the hardware reader initialization flag for the generated barcode.
            generator.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}