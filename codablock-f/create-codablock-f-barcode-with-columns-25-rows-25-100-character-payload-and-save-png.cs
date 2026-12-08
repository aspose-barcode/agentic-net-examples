// Title: Generate Codablock-F Barcode and Save as PNG
// Description: Demonstrates how to create a Codablock‑F barcode with a 100‑character payload, configure its matrix size, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of the BarcodeGenerator class together with EncodeTypes, BarCodeImageFormat, and the Parameters property to customize barcode appearance. Typical scenarios include generating barcodes for packaging, inventory tracking, and document automation where developers need fine‑grained control over symbology settings such as matrix dimensions. The code shows a common workflow: instantiate the generator, adjust parameters, and export the image.
// Prompt: Create a Codablock‑F barcode with Columns 25, Rows 25, 100‑character payload, and save PNG.
// Tags: codablock-f, barcode generation, png, aspose.barcode, encode types, image output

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
    /// Entry point of the application. Generates the barcode, configures its size, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "CodablockF.png");

        // Create a 100‑character payload consisting of repeated 'A' characters.
        string payload = new string('A', 100);

        // Initialize the barcode generator with Codablock‑F symbology and the payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.CodablockF, payload))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Configure the matrix size: 25 columns and 25 rows.
            generator.Parameters.Barcode.Codablock.Columns = 25;
            generator.Parameters.Barcode.Codablock.Rows = 25;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Codablock-F barcode saved to: {outputPath}");
    }
}