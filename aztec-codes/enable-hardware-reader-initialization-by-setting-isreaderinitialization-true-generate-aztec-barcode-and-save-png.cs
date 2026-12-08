// Title: Generate Aztec Barcode with Reader Initialization and Save as PNG
// Description: Demonstrates how to enable hardware reader initialization for an Aztec barcode, generate it, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and barcode parameters such as Aztec.IsReaderInitialization. Developers often need to create barcodes that can be pre‑initialized for hardware scanners, and this snippet shows the typical steps: configure dimensions, enable reader initialization, and export to a common image format.
// Prompt: Enable hardware reader initialization by setting IsReaderInitialization true, generate Aztec barcode, and save PNG.
// Tags: aztec, barcode, generation, reader-initialization, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Aztec barcode with reader initialization enabled
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "AztecReaderInitialization.png");

        // Initialize the barcode generator for the Aztec symbology with the desired text.
        using (BarcodeGenerator gen = new BarcodeGenerator(EncodeTypes.Aztec, "Aspose"))
        {
            // Set the module (X) dimension in pixels to control barcode size.
            gen.Parameters.Barcode.XDimension.Pixels = 10;

            // Enable hardware reader initialization so scanners can recognize the barcode immediately.
            gen.Parameters.Barcode.Aztec.IsReaderInitialization = true;

            // Save the generated barcode image to the specified path in PNG format.
            gen.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}