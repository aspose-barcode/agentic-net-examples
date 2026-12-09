// Title: Generate Code39Extended Barcode and Save as JPEG
// Description: Creates a Code39FullASCII barcode with a 2‑pixel X‑dimension and saves it as a JPEG image file.
// Category-Description: This example demonstrates how to use Aspose.BarCode for barcode generation in C#. It covers initializing a BarcodeGenerator with a specific symbology (Code39FullASCII), configuring barcode parameters such as XDimension, and saving the result in a common image format (JPEG). Developers working with product labeling, inventory systems, or any application requiring barcode creation will find these API classes—EncodeTypes, BarcodeGenerator, and BarCodeImageFormat—essential for generating high‑quality barcodes programmatically.
// Prompt: Generate a Code39Extended barcode with XDimension 2 pixels and save as JPEG.
// Tags: code39, code39fullascii, barcode, generation, jpeg, xdimension, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Code39FullASCII barcode with a custom X-dimension
/// and saving it as a JPEG image using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its size,
    /// saves it to disk, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output JPEG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "code39fullascii.jpg");

        // Initialize the barcode generator with Code39FullASCII symbology and the desired text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Code39FullASCII, "ABC-123"))
        {
            // Set the X-dimension (module width) to 2 pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Save the generated barcode as a JPEG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}