// Title: Generate MaxiCode barcode with extended ECICodetext (ISO‑8859‑7) and save as PNG
// Description: Demonstrates how to build an extended MaxiCode payload using MaxiCodeExtCodetextBuilder with ISO‑8859‑7 encoding, configure the generator for Extended mode, and export the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation series, illustrating the use of BarcodeGenerator, EncodeTypes, and MaxiCodeExtCodetextBuilder to create 2‑D barcodes. Developers working with MaxiCode often need to embed custom text in specific ECI encodings and switch between standard and extended encoding modes. The snippet shows typical steps—building codetext, setting barcode parameters, and saving the image—useful for inventory, shipping, and logistics applications.
// Prompt: Create payload with text and ECICodetext ISO_8859_7 using MaxiCodeExtCodetextBuilder, set EncodeMode to Extended, generate, and save as PNG.
// Tags: maxicode, barcode, extended, png, aspose.barcode, generation, ecicodetext, iso-8859-7

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MaxiCode barcode with extended ECICodetext (ISO‑8859‑7) and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Builds the extended codetext, configures the generator, and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Build extended codetext with ISO‑8859‑7 encoding
        MaxiCodeExtCodetextBuilder textBuilder = new MaxiCodeExtCodetextBuilder();
        textBuilder.AddECICodetext(ECIEncodings.ISO_8859_7, "Sample Text");
        string codetext = textBuilder.GetExtendedCodetext();

        // Determine output file path
        string outputPath = Path.Combine(Environment.CurrentDirectory, "maxicode_extended.png");

        // Generate MaxiCode barcode in Extended mode
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.MaxiCode, codetext))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 15f;
            generator.Parameters.Barcode.MaxiCode.EncodeMode = MaxiCodeEncodeMode.Extended;
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Extended mode";

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}