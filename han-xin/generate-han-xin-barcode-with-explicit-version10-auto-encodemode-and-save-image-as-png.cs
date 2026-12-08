// Title: Generate Han Xin Barcode with Version 10 and Auto EncodeMode
// Description: This example creates a Han Xin barcode using Aspose.BarCode, sets the barcode version to 10, enables automatic encoding mode, and saves the result as a PNG image.
// Category-Description: Demonstrates barcode generation with Aspose.BarCode's Han Xin symbology. The example shows how to configure barcode parameters such as version and encode mode via the BarcodeGenerator and its Parameters property, then export the barcode to a PNG file. Useful for developers needing to produce high‑density 2‑D barcodes for inventory, tracking, or data encoding scenarios.
// Prompt: Generate a Han Xin barcode with explicit Version10, Auto EncodeMode, and save image as PNG.
// Tags: hanxin,barcode,generation,version10,autocode,encode,png,aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Han Xin barcode with specific settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates output folder, configures the barcode generator,
    /// sets version and encode mode, saves the image, and writes the result path to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define and create the output directory relative to the current working directory.
        string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDirectory);

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDirectory, "HanXin_Version10.png");

        // Initialize the barcode generator for Han Xin symbology with sample data.
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, "Sample123"))
        {
            // Set the barcode version to 10 (high density).
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Version10;

            // Enable automatic encoding mode to let the library choose the optimal mode.
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Auto;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Han Xin barcode saved to: {outputPath}");
    }
}