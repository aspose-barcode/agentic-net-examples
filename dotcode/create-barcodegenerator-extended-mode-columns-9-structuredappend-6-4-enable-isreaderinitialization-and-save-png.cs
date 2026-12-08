// Title: Generate DotCode Extended Barcode with Structured Append and Reader Initialization
// Description: This example creates a DotCode barcode in Extended mode, sets the column count, configures Structured Append (6 total barcodes, current ID 4), enables the reader‑initialization flag, and saves the result as a PNG image.
// Category-Description: Demonstrates Aspose.BarCode generation features such as encoding mode selection, layout customization, and advanced options for DotCode symbology. It uses the BarcodeGenerator class together with EncodeTypes, DotCodeEncodeMode, and BarCodeImageFormat to produce a barcode image. Developers working with DotCode often need to control columns, Structured Append sequences, or hardware reader initialization, making this example a useful reference for similar tasks.
// Prompt: Create a BarcodeGenerator, Extended mode, columns 9, StructuredAppend 6/4, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, extended, structuredappend, readerinitialization, png, aspose.barcode, barcodegenerator, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a DotCode barcode with extended encoding, column configuration,
/// structured append settings, and reader initialization, then saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DotCodeExtended.png");

        // Initialize the barcode generator for DotCode symbology with sample data
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Increase X dimension for better visual size
            gen.Parameters.Barcode.XDimension.Pixels = 10;

            // Set encoding mode to Extended
            gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended;

            // Define the number of columns in the barcode matrix
            gen.Parameters.Barcode.DotCode.Columns = 9;

            // Configure Structured Append: total of 6 barcodes, this is barcode #4
            gen.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 6;
            gen.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 4;

            // Enable the hardware reader initialization flag
            gen.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}