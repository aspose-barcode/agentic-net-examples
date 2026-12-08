// Title: Barcode Generation with Optional Forced Checksum Visibility
// Description: Demonstrates generating a Code128 barcode and optionally forcing the checksum to be displayed regardless of the symbology's default behavior.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class together with its Parameters.Barcode settings. Developers often need to customize barcode appearance—such as always showing the checksum—when integrating barcodes into inventory, shipping, or point‑of‑sale systems. The snippet illustrates typical steps: selecting a symbology, configuring generation options, and saving the image.
// Prompt: Extend the barcode generation routine to accept a flag that forces checksum visibility regardless of symbology defaults.
// Tags: barcode, symbology, checksum, generation, png, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a barcode image and optionally forces checksum visibility.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts an optional command‑line argument (true/false) to force checksum display.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument parsed as a boolean flag.</param>
    static void Main(string[] args)
    {
        // Parse optional flag that determines whether to force checksum visibility
        bool forceShowChecksum = false;
        if (args.Length > 0 && bool.TryParse(args[0], out bool parsed))
        {
            forceShowChecksum = parsed;
        }

        // Define barcode data and symbology (Code128 in this case)
        string codeText = "123456";
        BaseEncodeType encodeType = EncodeTypes.Code128;

        // Prepare output directory and file path
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        Directory.CreateDirectory(outputDir);
        string outputPath = Path.Combine(outputDir, "barcode.png");

        // Generate the barcode with the optional checksum visibility setting
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Apply the flag to always show the checksum, if requested
            generator.Parameters.Barcode.ChecksumAlwaysShow = forceShowChecksum;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved and the checksum setting used
        Console.WriteLine($"Barcode saved to: {outputPath}");
        Console.WriteLine($"Checksum visibility forced: {forceShowChecksum}");
    }
}