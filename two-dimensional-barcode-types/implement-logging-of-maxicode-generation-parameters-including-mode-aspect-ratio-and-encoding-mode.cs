// Title: Generate MaxiCode barcode and log generation parameters
// Description: Demonstrates creating a MaxiCode barcode (Mode2) with custom dimensions, logging its generation settings, and saving the image as PNG.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.MaxiCode. It covers setting MaxiCode-specific parameters such as mode, encode mode, and aspect ratio, which are common tasks for developers needing high‑density 2‑D barcodes in logistics and tracking applications. The snippet serves as a reference for creating, configuring, and exporting MaxiCode symbols using the Aspose.BarCode API.
// Prompt: Implement logging of MaxiCode generation parameters, including mode, aspect ratio, and encoding mode.
// Tags: barcode, maxicode, generation, logging, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a MaxiCode barcode, logs its key parameters,
/// and saves the resulting image to a temporary directory.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Prepare output directory in the system temporary folder
        string outputDir = Path.Combine(Path.GetTempPath(), "MaxiCodeDemo");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "MaxiCode.png");

        // Build codetext for MaxiCode Mode2 using control characters
        char gs = '\u001d'; // Group Separator
        char rs = '\u001e'; // Record Separator
        char eot = '\u0004'; // End of Transmission
        string codetext = $"[)>{rs}01{gs}123456789{gs}056{gs}001{gs}ADDITIONAL{eot}";

        // Create a barcode generator for MaxiCode with the prepared codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codetext))
        {
            // Configure visual and MaxiCode‑specific parameters
            generator.Parameters.Barcode.XDimension.Pixels = 15;
            generator.Parameters.Barcode.MaxiCode.Mode = MaxiCodeMode.Mode2;
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Auto;
            generator.Parameters.Barcode.MaxiCode.AspectRatio = 0.5f;

            // Log the configured MaxiCode generation parameters to the console
            Console.WriteLine("MaxiCode Generation Parameters:");
            Console.WriteLine($"  Mode        : {generator.Parameters.Barcode.MaxiCode.Mode}");
            Console.WriteLine($"  EncodeMode  : {generator.Parameters.Barcode.MaxiCode.EncodeMode}");
            Console.WriteLine($"  AspectRatio : {generator.Parameters.Barcode.MaxiCode.AspectRatio}");

            // Save the generated barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}