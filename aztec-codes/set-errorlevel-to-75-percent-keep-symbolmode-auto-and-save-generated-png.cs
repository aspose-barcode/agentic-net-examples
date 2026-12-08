// Title: Generate Aztec Barcode with 75% Error Correction and Auto Symbol Mode
// Description: Demonstrates how to create an Aztec barcode, set its error correction level to 75 percent, keep the symbol mode on Auto, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator with Aztec symbology. It covers configuring Aztec-specific parameters such as ErrorLevel and SymbolMode, and exporting the barcode to a PNG file. Developers working with 2‑D barcodes often need to adjust error correction and symbol sizing to meet scanning reliability requirements.
// Prompt: Set ErrorLevel to 75 percent, keep SymbolMode Auto, and save generated PNG.
// Tags: aztec, errorcorrection, symbolmode, png, barcode generation, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Aztec barcode with specific settings and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates an output folder, configures the barcode generator,
    /// and writes the generated image to disk.
    /// </summary>
    static void Main()
    {
        // Prepare the output directory where the PNG will be saved
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Define the text to encode in the barcode
        string codeText = "Sample";

        // Initialize the barcode generator for Aztec symbology with the sample text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, codeText))
        {
            // Set the Aztec error correction level to 75%
            generator.Parameters.Barcode.Aztec.ErrorLevel = 75;

            // Ensure the symbol mode remains set to Auto (default behavior)
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Auto;

            // Build the full path for the output PNG file
            string outputPath = Path.Combine(outputDir, "Aztec_ErrorLevel75_Auto.png");

            // Save the generated barcode image as a PNG file
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user that the barcode has been successfully generated
        Console.WriteLine("Barcode generated and saved successfully.");
    }
}