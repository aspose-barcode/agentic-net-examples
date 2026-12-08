// Title: Generate GS1 DataMatrix barcode with custom colors
// Description: Demonstrates how to create a GS1 DataMatrix barcode, set its foreground to blue and background to white, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and rendering parameters to customize barcode appearance. Typical scenarios include producing machine‑readable GS1 DataMatrix symbols for packaging or inventory systems where brand colors are required. Developers often need to adjust BarColor, BackColor, and output format when integrating barcode creation into .NET applications.
// Prompt: Set foreground color to blue and background color to white for a GS1 DataMatrix barcode.
// Tags: gs1, datamatrix, barcode, color, png, generation, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that generates a GS1 DataMatrix barcode with custom foreground and background colors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output folder, generates the barcode, saves it as PNG, and writes the result path to the console.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory to store the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "Gs1DataMatrixDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the PNG output.
        string outputPath = Path.Combine(outputDir, "gs1_datamatrix.png");

        // Initialize the barcode generator for GS1 DataMatrix with sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1DataMatrix, "(01)12345678901231"))
        {
            // Set the barcode's foreground (bars) color to blue.
            generator.Parameters.Barcode.BarColor = Color.Blue;

            // Set the image background color to white.
            generator.Parameters.BackColor = Color.White;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"GS1 DataMatrix barcode saved to: {outputPath}");
    }
}