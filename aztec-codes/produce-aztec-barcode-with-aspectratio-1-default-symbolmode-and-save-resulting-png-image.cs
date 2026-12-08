// Title: Generate Aztec barcode with custom aspect ratio
// Description: Demonstrates creating an Aztec barcode, setting its AspectRatio to 1, and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as AspectRatio for Aztec symbology. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes, common for developers needing to produce custom barcodes for printing, labeling, or digital display.
// Prompt: Produce Aztec barcode with AspectRatio 1, default SymbolMode, and save the resulting PNG image.
// Tags: aztec, barcode, aspectratio, png, generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode with a specific aspect ratio and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output directory, configures the barcode generator, and writes the image file.
    /// </summary>
    static void Main(string[] args)
    {
        // Build the output directory path relative to the current working directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        // Ensure the output directory exists
        Directory.CreateDirectory(outputDir);

        // Define the full file path for the resulting PNG image
        string filePath = Path.Combine(outputDir, "AztecAspectRatio1.png");

        // Initialize the barcode generator for Aztec symbology with sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "Sample"))
        {
            // Set the Aztec barcode's aspect ratio to 1 (default SymbolMode is used)
            generator.Parameters.Barcode.Aztec.AspectRatio = 1f;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(filePath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Aztec barcode saved to: {filePath}");
    }
}