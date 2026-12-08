// Title: Generate DotCode barcode with binary mode, custom columns, and structured append
// Description: Demonstrates creating a DotCode barcode in binary encoding, setting column count, and configuring structured append parameters before saving as PNG.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and DotCode settings. Typical use cases include generating high‑density DotCode symbols with custom layout and structured append for splitting data across multiple barcodes. Developers often need to adjust columns, encoding mode, and structured append counts to meet specific scanning requirements.
// Prompt: Create a BarcodeGenerator, set Binary mode, columns 9, StructuredAppend count 8 id 3, and save PNG.
// Tags: dotcode, binary, structuredappend, barcode generation, png, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DotCode barcode with specific settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Determine the output file path in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "dotcode.png");

        // Initialize the barcode generator for DotCode symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "SampleData"))
        {
            // Set the number of columns in the DotCode matrix.
            generator.Parameters.Barcode.DotCode.Columns = 9;

            // Use binary encoding mode for the DotCode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Configure structured append: total barcodes count and the identifier for this barcode.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 8;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 3;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}