// Title: Generate Aztec Rune barcode with numeric payload
// Description: Demonstrates creating an Aztec barcode in Rune SymbolMode using a numeric payload and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Aztec barcode parameters such as SymbolMode and X‑Dimension. It shows typical usage of the BarcodeGenerator class and its Parameters property for creating custom barcodes, a common task for developers needing high‑density 2‑D codes in .NET applications.
// Prompt: Generate an Aztec barcode using Rune SymbolMode for numeric payload 0‑255 and save PNG.
// Tags: aztec, rune, barcode, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an Aztec barcode in Rune SymbolMode and saving it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates the barcode, configures parameters, and writes the image to a temporary file.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary directory
        string outputPath = Path.Combine(Path.GetTempPath(), "AztecRune.png");

        // Initialize the barcode generator for Aztec type with a numeric payload (0‑255)
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "123"))
        {
            // Configure the Aztec barcode to use Rune SymbolMode (numeric range 0‑255)
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Rune;

            // Set the module size (X‑Dimension) to 4 pixels for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Save the generated barcode as a PNG image to the specified path
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the PNG file has been saved
        Console.WriteLine($"Aztec Rune barcode saved to: {outputPath}");
    }
}