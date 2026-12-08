// Title: Generate Deutsche Post Identcode barcode and save as BMP
// Description: Demonstrates creating a Deutsche Post Identcode barcode with specific data and saving it as a BMP image file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class with EncodeTypes.DeutschePostIdentcode to produce barcodes. Typical use cases include generating postal barcodes for mailing applications, where developers need to create and export barcode images in various formats. The example highlights common steps: initializing the generator, configuring data, and saving the output using BarCodeImageFormat.
// Prompt: Create a Deutsche Post Identcode barcode with data "87654321098" and save as BMP.
// Tags: deutschepostidentcode, barcode generation, bmp, aspose.barcode, aspose.barcode.generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Deutsche Post Identcode barcode and saves it as a BMP file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and handles any errors.
    /// </summary>
    static void Main()
    {
        // Define the output file name.
        const string outputFile = "Identcode.bmp";

        try
        {
            // Initialize the barcode generator with the desired symbology and data.
            using (var generator = new BarcodeGenerator(EncodeTypes.DeutschePostIdentcode, "87654321098"))
            {
                // Save the generated barcode image in BMP format.
                generator.Save(outputFile, BarCodeImageFormat.Bmp);
            }

            // Inform the user that the barcode was saved successfully.
            Console.WriteLine($"Barcode saved to {outputFile}");
        }
        catch (Exception ex)
        {
            // Output any errors that occur during barcode generation or saving.
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}