// Title: Generate Aztec barcode with custom XDimension and save as BMP
// Description: This example creates an Aztec barcode using Aspose.BarCode, sets the X‑dimension to 3 pixels, and saves the image as a BMP file. It demonstrates how to configure barcode size and output format.
// Category-Description: This sample belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Aztec. Developers often need to customize barcode dimensions (XDimension) and export to various image formats such as BMP, PNG, or JPEG. The example shows typical steps: instantiate the generator, adjust parameters, and save the result, which is useful for applications that require high‑resolution or size‑specific barcodes.
// Prompt: Generate an Aztec barcode with XDimension 3 pixels and save as BMP.
// Tags: aztec, barcode, generation, xdimension, bmp, aspose.barcode, imageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating an Aztec barcode with a custom XDimension and saving it as a BMP image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode using optional command‑line text and writes the BMP file to the current directory.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument is used as the barcode text if provided.</param>
    static void Main(string[] args)
    {
        // Determine barcode text from arguments or use a default value
        string codeText = args.Length > 0 ? args[0] : "Sample Aztec";

        // Build the full output file path in the current working directory
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AztecBarcode.bmp");

        // Create a BarcodeGenerator for the Aztec symbology with the specified text
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Aztec, codeText))
        {
            // Set the XDimension (module width) to 3 pixels
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode as a BMP image
            generator.Save(outputPath, BarCodeImageFormat.Bmp);
        }

        // Output the location of the saved barcode file
        Console.WriteLine($"Aztec barcode saved to: {outputPath}");
    }
}