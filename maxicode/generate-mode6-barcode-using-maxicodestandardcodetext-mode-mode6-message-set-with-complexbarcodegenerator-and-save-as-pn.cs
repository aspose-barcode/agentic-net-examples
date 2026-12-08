// Title: Generate MaxiCode Mode6 Barcode and Save as PNG
// Description: Demonstrates how to create a MaxiCode barcode in Mode 6 using Aspose.BarCode's ComplexBarcodeGenerator and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on complex barcode types such as MaxiCode. It showcases the use of MaxiCodeStandardCodetext, ComplexBarcodeGenerator, and related parameter settings to produce high‑density 2‑D barcodes for logistics and tracking applications. Developers often need to configure mode, message content, and visual appearance before exporting the barcode to common image formats.
// Prompt: Generate Mode6 barcode using MaxiCodeStandardCodetext (Mode = Mode6, Message set) with ComplexBarcodeGenerator, and save as PNG.
// Tags: maxicode, mode6, complexbarcodegenerator, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a MaxiCode Mode6 barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the codetext, configures visual parameters, and writes the barcode image.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "MaxiCodeMode6.png");

        // Create a standard MaxiCode codetext instance.
        MaxiCodeStandardCodetext codetext = new MaxiCodeStandardCodetext();

        // Set the barcode mode to Mode6 (hardware reader mode).
        codetext.Mode = MaxiCodeMode.Mode6;

        // Set the message that will be encoded in the barcode.
        codetext.Message = "Sample Message";

        // Initialize the ComplexBarcodeGenerator with the prepared codetext.
        using (ComplexBarcodeGenerator generator = new ComplexBarcodeGenerator(codetext))
        {
            // Optional: adjust visual appearance of the barcode.
            generator.Parameters.Barcode.XDimension.Pixels = 10f;               // Size of a single module.
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black; // Barcode foreground color.
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;        // Background color.

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"MaxiCode Mode6 barcode saved to: {outputPath}");
    }
}