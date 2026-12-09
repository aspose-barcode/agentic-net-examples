// Title: Generate DotCode barcode with Structured Append and save as PNG
// Description: Demonstrates creating a DotCode barcode in Auto encoding mode, configuring Structured Append with three symbols, and saving the result as a PNG image.
// Category-Description: Shows how to use Aspose.BarCode's BarcodeGenerator for DotCode symbology, covering encoding mode selection, Structured Append settings, and image export. This example belongs to the barcode generation category, illustrating typical use cases such as multi-part barcode creation and image output. Developers working with Aspose.BarCode often need to configure symbology-specific parameters and save barcodes in various formats.
// Prompt: Generate a DotCode barcode with Auto mode, StructuredAppend count 3 id 1, and save PNG.
// Tags: dotcode, structuredappend, barcode generation, png, aspose.barcode, encode mode, xdimension

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with Structured Append and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeAutoStructuredAppend.png");

        // Initialize the barcode generator for DotCode symbology with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Set encoding mode to Auto (explicitly, though it's the default).
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Auto;

            // Configure Structured Append: three barcodes in the sequence, this barcode has ID 1.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 3;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 1;

            // Optional: define the module (pixel) size for better visual quality.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file was saved.
        Console.WriteLine($"DotCode barcode saved to: {outputPath}");
    }
}