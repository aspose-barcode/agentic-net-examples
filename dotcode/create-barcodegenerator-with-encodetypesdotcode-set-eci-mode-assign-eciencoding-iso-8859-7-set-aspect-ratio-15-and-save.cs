// Title: Generate DotCode barcode with ECI encoding and custom aspect ratio
// Description: Demonstrates creating a DotCode barcode, enabling ECI mode, selecting ISO‑8859‑7 encoding, adjusting the aspect ratio, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as EncodeTypes, ECI settings, and visual properties using the BarcodeGenerator and its Parameters.Barcode.DotCode classes. Typical use cases include producing high‑density DotCode symbols for multilingual data, customizing appearance, and exporting to common image formats. Developers working with barcode creation often need to set encoding, size, and output options programmatically.
// Prompt: Create a BarcodeGenerator with EncodeTypes.DotCode, set ECI mode, assign ECIEncoding ISO_8859_7, set aspect ratio 1.5, and save PNG.
// Tags: dotcode, eci, iso_8859_7, aspectratio, png, barcodegenerator, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode with ECI encoding and a custom aspect ratio,
/// then saves it as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Text to encode – Greek characters to demonstrate ISO‑8859‑7 (Greek) encoding.
        string codeText = "ΑΒΓΔΕ";

        // Initialize the barcode generator for DotCode with the specified text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, codeText))
        {
            // Enable ECI (Extended Channel Interpretation) mode.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;

            // Specify the ECI encoding to ISO‑8859‑7 (Greek).
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.ISO_8859_7;

            // Adjust the visual aspect ratio of the DotCode symbol.
            generator.Parameters.Barcode.DotCode.AspectRatio = 1.5f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}