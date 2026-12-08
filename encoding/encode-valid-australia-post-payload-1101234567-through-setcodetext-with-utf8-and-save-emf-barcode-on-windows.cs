// Title: Encode Australia Post barcode and save as EMF
// Description: Demonstrates encoding a valid Australia Post payload using UTF-8 and exporting the barcode to an EMF file on Windows.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to create barcodes with specific symbology (AustraliaPost), configure dimensions, and export to vector formats. It showcases key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, which developers commonly use for automated label creation, printing, and integration into Windows applications.
// Prompt: Encode the valid Australia Post payload "1101234567" through SetCodeText with UTF-8 and save an EMF barcode on Windows.
// Tags: australia post, barcode generation, emf, utf-8, aspnet.barcode, setcodetext

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates an Australia Post barcode,
/// encodes a payload using UTF-8, and saves the result as an EMF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output EMF file in the current directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "AustraliaPost.emf");

        // Create a BarcodeGenerator for the Australia Post symbology.
        using (var generator = new BarcodeGenerator(EncodeTypes.AustraliaPost))
        {
            // Set the barcode text (payload) using UTF-8 encoding.
            generator.SetCodeText("1101234567", Encoding.UTF8);

            // Configure visual parameters: X-dimension and bar height in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.BarHeight.Pixels = 50f;

            try
            {
                // Save the generated barcode as an EMF image.
                generator.Save(outputPath, BarCodeImageFormat.Emf);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Provide a friendly message if the evaluation license blocks EMF export.
                if (ex.Message.Contains("evaluation"))
                {
                    Console.WriteLine("EMF export requires a valid Aspose.BarCode license.");
                }
                else
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }
    }
}