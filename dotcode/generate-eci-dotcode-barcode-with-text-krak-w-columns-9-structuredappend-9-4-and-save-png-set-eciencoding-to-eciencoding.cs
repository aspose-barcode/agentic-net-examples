// Title: Generate ECI DotCode barcode and save as PNG
// Description: Demonstrates creating a DotCode barcode in ECI mode with UTF-8 encoding, setting columns and structured-append parameters, and saving the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.DotCode. It shows typical use cases such as configuring ECI encoding, adjusting DotCode-specific settings (columns, structured append), and exporting the barcode to a common image format. Developers working with barcode creation, especially DotCode and ECI, can reference this pattern for similar implementations.
// Prompt: Generate an ECI DotCode barcode with text 'Kraków', columns 9, StructuredAppend 9/4, and save PNG. Set ECIEncoding to ECIEncodings.UTF8.
// Tags: dotcode, eci, barcode, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates an ECI‑enabled DotCode barcode and saves it as a PNG file.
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
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DotCode_ECI.png");

        // Initialize the barcode generator for DotCode with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DotCode, "Kraków"))
        {
            // Enable ECI mode and specify UTF‑8 as the encoding.
            generator.Parameters.Barcode.DotCode.EncodeMode = DotCodeEncodeMode.ECI;
            generator.Parameters.Barcode.DotCode.ECIEncoding = ECIEncodings.UTF8;

            // Configure DotCode‑specific options: number of columns and structured‑append settings.
            generator.Parameters.Barcode.DotCode.Columns = 9;
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodesCount = 9; // Total barcodes in the structured append sequence.
            generator.Parameters.Barcode.DotCode.StructuredAppendModeBarcodeId = 4;    // Position of this barcode within the sequence.

            // Render the barcode and save it as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}