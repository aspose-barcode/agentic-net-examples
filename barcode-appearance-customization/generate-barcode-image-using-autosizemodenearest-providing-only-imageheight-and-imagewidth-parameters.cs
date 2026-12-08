// Title: Generate DataMatrix barcode with AutoSizeMode.Nearest using Aspose.BarCode
// Description: Demonstrates how to create a DataMatrix barcode image by setting AutoSizeMode to Nearest and specifying only image width and height.
// Category-Description: This example belongs to the Aspose.BarCode image generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and AutoSizeMode for sizing barcodes. Typical scenarios include generating QR or DataMatrix codes where the exact pixel dimensions are required while letting the library choose the optimal module size. Developers often need to control output dimensions without manually calculating module sizes, and this pattern shows the recommended approach.
// Prompt: Generate a barcode image using AutoSizeMode.Nearest, providing only ImageHeight and ImageWidth parameters.
// Tags: datamatrix, autosizemode, nearest, imagegeneration, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DataMatrix barcode image using Aspose.BarCode.
/// The barcode is sized with AutoSizeMode.Nearest and only the image width and height are specified.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Creates a temporary output folder, generates the barcode, saves it as PNG, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory for the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG output.
        string outputPath = Path.Combine(outputDir, "AutoSizeNearest.png");

        // Initialize the barcode generator for DataMatrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Set the auto‑size mode to let the library choose the optimal module size.
            generator.Parameters.AutoSizeMode = AutoSizeMode.Nearest;

            // Specify the desired image dimensions (in pixels). Only width and height are set.
            generator.Parameters.ImageWidth.Pixels = 300f;
            generator.Parameters.ImageHeight.Pixels = 300f;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}