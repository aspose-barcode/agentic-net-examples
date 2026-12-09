// Title: Generate DotCode Binary Barcode with Structured Append and Reader Initialization
// Description: Demonstrates creating a DotCode barcode in binary mode, configuring 9 columns, structured‑append settings (4 barcodes, ID 2), enabling reader initialization, and saving the result as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with DotCode symbology. It shows typical use cases such as setting encode mode, column count, structured‑append parameters, and reader‑initialization flag, which developers often need when creating high‑density 2‑D barcodes for printing and scanning workflows.
// Prompt: Create a BarcodeGenerator, Binary mode, columns 9, StructuredAppend 4/2, enable IsReaderInitialization, and save PNG.
// Tags: dotcode, binary, structuredappend, readerinitialization, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with specific settings.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode and writes it to a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCodeBinaryStructuredAppend.png");

        // Initialize the BarcodeGenerator for DotCode symbology with sample text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.DotCode, "Sample"))
        {
            // Set the X dimension (pixel size) of the barcode modules.
            gen.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure the barcode to use Binary encode mode.
            gen.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Binary;

            // Set the number of columns in the DotCode matrix.
            gen.Parameters.Barcode.DotCode.Columns = 9;

            // Define Structured Append settings: total barcodes count = 4.
            gen.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 4;

            // Define Structured Append settings: current barcode ID = 2.
            gen.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 2;

            // Enable reader initialization to allow the scanner to recognize the barcode without a separate start pattern.
            gen.Parameters.Barcode.DotCode.IsReaderInitialization = true;

            // Save the generated barcode as a PNG image to the specified path.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}