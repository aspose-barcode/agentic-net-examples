// Title: Save barcode with custom colors to a unique GUID file path
// Description: Demonstrates generating a Code128 barcode, applying custom foreground and background colors, and saving it as a PNG file with a unique filename that includes a GUID.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to customize barcode appearance using the BarcodeGenerator class and its Parameters properties. Typical use cases include branding, visual distinction, and integrating barcodes into UI designs where specific colors are required. Developers often need to set bar and background colors and save the image to a uniquely named file for later retrieval or distribution.
// Prompt: Save a barcode with custom colors to a file path that includes a GUID for uniqueness.
// Tags: barcode, code128, custom colors, png, guid, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Generates a Code128 barcode with custom colors and saves it to a uniquely named PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the output directory, builds a unique file path,
    /// configures barcode colors, saves the image, and writes the result to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory inside the system temporary folder and ensure it exists.
        string outputDir = Path.Combine(Path.GetTempPath(), "Barcodes");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build a unique file name using a GUID and combine it with the output directory.
        string filePath = Path.Combine(outputDir, $"{Guid.NewGuid()}.png");

        // Initialize the barcode generator for Code128 with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            // Apply custom colors: green background and red bars.
            generator.Parameters.BackColor = Color.Green;
            generator.Parameters.Barcode.BarColor = Color.Red;

            // Save the generated barcode as a PNG image to the unique file path.
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {filePath}");
    }
}