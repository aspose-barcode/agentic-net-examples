// Title: Generate Aztec Rune barcode with numeric payload and save as PNG
// Description: Demonstrates creating an Aztec barcode in Rune SymbolMode using a numeric payload of 255 and exporting it to a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure Aztec barcode parameters such as SymbolMode. It uses the BarcodeGenerator class with EncodeTypes.Aztec and shows typical steps: setting payload, adjusting Aztec-specific options, and saving the result. Developers often need similar code to produce Aztec barcodes for data encoding, QR alternatives, or compact storage.
// Prompt: Generate Aztec barcode Rune SymbolMode with numeric payload 255 and export PNG file.
// Tags: aztec, rune, symbolmode, barcode, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an Aztec barcode in Rune SymbolMode with a numeric payload
/// and saves it as a PNG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecRune255.png");

        // Initialize the barcode generator with Aztec symbology and the numeric payload "255".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, "255"))
        {
            // Configure the Aztec-specific parameter to use Rune SymbolMode.
            generator.Parameters.Barcode.Aztec.SymbolMode = AztecSymbolMode.Rune;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Aztec Rune barcode saved to: {outputPath}");
    }
}