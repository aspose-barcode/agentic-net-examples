// Title: Generate Micro PDF417 barcode with Macro05 and save as PNG
// Description: Demonstrates how to create a Micro PDF417 barcode, assign the Macro05 character, and export the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator with MicroPdf417 symbology. It highlights setting macro characters (MacroCharacter enum) to embed additional data, configuring barcode dimensions, and saving the result in a common image format. Developers working with high‑density 2‑D barcodes often need to customize macro characters for batch processing or data segmentation, and this snippet provides a concise reference.
// Prompt: Apply macro character Macro05 to Micro PDF417 by assigning MacroCharacters property, generate barcode, and save PNG.
// Tags: micro pdf417, macro character, barcode generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Micro PDF417 barcode with the Macro05 character
/// and saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures its parameters, and writes the output file.
    /// </summary>
    static void Main()
    {
        // Determine the output directory relative to the current working folder.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir); // Ensure the directory exists.

        // Build the full file path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "MicroPdf417Macro05.png");

        // Initialize the barcode generator with MicroPdf417 symbology and the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.MicroPdf417, "12345ABC"))
        {
            // Set the X-dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure PDF417-specific settings: number of columns.
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Assign the Macro05 character to embed macro information.
            generator.Parameters.Barcode.Pdf417.MacroCharacters = MacroCharacter.Macro05;

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}