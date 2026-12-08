// Title: Generate DotCode barcode with extended mode and UTF-8 encoding
// Description: Demonstrates creating a DotCode barcode using Aspose.BarCode, applying extended mode with FNC1 and custom text, setting columns, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator together with DotCodeExtCodetextBuilder to produce DotCode symbols. It covers setting EncodeMode, ECIEncoding, and layout parameters such as columns. Developers working with 2D barcode creation, especially DotCode, often need to customize codetext, encoding, and image output, making this a useful reference for similar tasks.
// Prompt: Create a BarcodeGenerator with EncodeTypes.DotCode, use DotCodeExtCodetextBuilder with FNC1 and 'XYZ', set columns to 9, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, generation, png, barcodegenerator, dotcodeextcodetextbuilder, eciencoding

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a DotCode barcode in extended mode,
/// applies UTF-8 ECI encoding, and saves the image as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode.png");

        // Build extended codetext: start with FNC1 identifier, then add plain text "XYZ".
        DotCodeExtCodetextBuilder textBuilder = new DotCodeExtCodetextBuilder();
        textBuilder.AddFNC1FormatIdentifier();   // Insert FNC1 as required for extended mode.
        textBuilder.AddPlainCodetext("XYZ");      // Append the user data.
        string codetext = textBuilder.GetExtendedCodetext();

        // Create a BarcodeGenerator for DotCode using the constructed codetext.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DotCode, codetext))
        {
            // Configure DotCode specific parameters.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.Extended; // Enable extended mode.
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;          // Set character encoding to UTF‑8.
            generator.Parameters.Barcode.DotCode.Columns = 9;                             // Define number of columns; rows are auto‑calculated.

            // Render and save the barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}