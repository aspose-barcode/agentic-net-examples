// Title: Generate and Save a Mailmark Barcode as JPEG
// Description: Demonstrates creating a Mailmark (C type) barcode using Aspose.BarCode and saving it as a JPEG image to a designated folder.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to use the BarcodeGenerator class with EncodeTypes.Mailmark to produce high‑resolution barcodes. Typical use cases include encoding postal Mailmark data for printing or digital distribution. Developers often need to customize dimensions and export formats such as JPEG, PNG, or PDF.
// Prompt: Save the generated Mailmark barcode as a JPEG file to a specified output folder.
// Tags: mailmark, barcode, generation, jpeg, output, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a Mailmark barcode and saves it as a JPEG file.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Mailmark barcode with sample data, configures its appearance, and writes the image to the Output folder.
    /// </summary>
    static void Main()
    {
        // Define the output folder path relative to the current working directory and ensure it exists.
        string outputFolder = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }

        // Combine the folder path with the desired file name to create the full output file path.
        string outputPath = Path.Combine(outputFolder, "MailmarkBarcode.jpg");

        // Sample Mailmark code text (Mailmark C type example).
        string codeText = "21B2254800659JW5O9QA6Y";

        // Create a BarcodeGenerator for the Mailmark symbology using the sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Mailmark, codeText))
        {
            // Optional: adjust the barcode's visual dimensions.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;   // Width of a single module.
            generator.Parameters.Barcode.BarHeight.Pixels = 50f; // Height of the barcode bars.

            // Save the generated barcode as a JPEG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"Mailmark barcode saved to: {outputPath}");
    }
}