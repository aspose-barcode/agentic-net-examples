// Title: Generate Codablock‑F Barcode and Save as PNG
// Description: Demonstrates creating a Codablock‑F barcode with specific column and row settings and a 20‑character payload, then saving it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.CodablockF. Developers commonly need to configure barcode dimensions (columns, rows, X‑dimension) and export the result to common image formats such as PNG. The snippet shows typical steps: instantiate the generator, adjust parameters, and save the image.
// Prompt: Create a Codablock‑F barcode with Columns 55, Rows 30, 20‑character payload, and output PNG.
// Tags: codablock-f, barcode, generation, png, aspose.barcode, encode-types, image-output

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Codablock‑F barcode and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Creates the barcode, configures its layout, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "CodablockF.png");

        // 20‑character payload for the barcode.
        string codeText = "12345678901234567890";

        // Initialize the barcode generator with the Codablock‑F symbology and the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, codeText))
        {
            // Optional: set the module (X‑dimension) size to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Configure the barcode layout: 55 columns and 30 rows.
            generator.Parameters.Barcode.Codablock.Columns = 55;
            generator.Parameters.Barcode.Codablock.Rows = 30;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}