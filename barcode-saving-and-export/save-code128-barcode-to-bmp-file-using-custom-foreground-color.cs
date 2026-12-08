// Title: Save Code128 barcode as BMP with custom color
// Description: Demonstrates generating a Code128 barcode, applying a custom foreground color, and saving it as a BMP image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class. It shows setting the BarColor property to change the foreground color, selecting the Code128 symbology, and exporting the result to a BMP file. Developers working with barcode creation often need to adjust colors and output formats for branding or printing requirements.
// Prompt: Save a Code128 barcode to a BMP file using a custom foreground color.
// Tags: code128, barcode, generation, color, bmp, aspose.barcode, aspose.drawing

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Entry point for the barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Code128 barcode with a custom blue foreground and saves it as a BMP file.
    /// </summary>
    static void Main()
    {
        // Define the output directory inside the system's temporary folder.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeOutput");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full path for the BMP file to be saved.
        string outputPath = Path.Combine(outputDir, "Code128.bmp");

        // Initialize the barcode generator with Code128 symbology and the desired data.
        BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678");

        // Set the barcode's foreground (bar) color to blue.
        generator.Parameters.Barcode.BarColor = Color.Blue;

        // Save the generated barcode as a BMP image to the specified path.
        generator.Save(outputPath, BarCodeImageFormat.Bmp);

        // Output the location of the saved barcode file.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}