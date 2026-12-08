// Title: Generate Postnet Barcode for ZIP Code and Save as PNG
// Description: Demonstrates how to create a Postnet barcode representing a US ZIP code using Aspose.BarCode and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.Postnet. Developers often need to generate postal barcodes for mailing applications, requiring setting the barcode type, providing the numeric code text, and exporting the image in common formats such as PNG, JPEG, or BMP. The key classes are BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which are commonly used for creating and saving various barcode symbologies.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.Postnet, give a ZIP code, and save the resulting barcode image.
// Tags: postnet, barcode, generation, png, aspose.barcode, encode types, zip code

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Postnet barcode for a ZIP code and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the output directory, generates the barcode, and writes the file path to the console.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists; create it if it does not.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Build the full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "PostnetBarcode.png");

        // Initialize the barcode generator with Postnet type and an empty initial code text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Postnet, ""))
        {
            // Explicitly set the barcode type (redundant but shown for clarity).
            generator.BarcodeType = EncodeTypes.Postnet;

            // Set the ZIP code to be encoded in the barcode.
            generator.CodeText = "12345";

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}