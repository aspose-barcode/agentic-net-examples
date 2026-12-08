// Title: Generate Swiss Post Additional Service Barcodes (Codes 0327 & 0328)
// Description: Demonstrates how to create Swiss Post Additional Service barcodes for specific service codes, configure the bar appearance, and save them as PNG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of the BarcodeGenerator class with EncodeTypes.SwissPostParcel to produce Swiss Post Additional Service barcodes. Typical use cases include automating the creation of shipping labels or service identifiers for postal logistics. Developers often need to customize barcode parameters such as FilledBars and export the result to common image formats.
// Prompt: Generate a Swiss Post Additional Service barcode for codes 0327 and 0328, set FilledBars false, and save PNG.
// Tags: swisspost, additionalservice, barcode, generation, png, aspnet, aspose.barcode, encode-types, filledbars

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates Swiss Post Additional Service barcodes for
/// the service codes 0327 and 0328, disables filled bars, and saves the images as PNG files.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output directory, generates the barcodes, and writes a status message.
    /// </summary>
    static void Main()
    {
        // Define the output directory relative to the current working directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");

        // Ensure the output directory exists.
        Directory.CreateDirectory(outputDir);

        // Generate and save the barcode for service code 0327.
        GenerateAndSave("0327", Path.Combine(outputDir, "SwissPostAdditionalService_0327.png"));

        // Generate and save the barcode for service code 0328.
        GenerateAndSave("0328", Path.Combine(outputDir, "SwissPostAdditionalService_0328.png"));

        // Inform the user that the barcodes have been generated.
        Console.WriteLine("Barcodes generated.");
    }

    /// <summary>
    /// Generates a Swiss Post Additional Service barcode for the specified code and saves it to the given file path.
    /// </summary>
    /// <param name="code">The service code to encode (e.g., "0327").</param>
    /// <param name="filePath">The full file path where the PNG image will be saved.</param>
    static void GenerateAndSave(string code, string filePath)
    {
        // Initialize the barcode generator with Swiss Post Parcel symbology and the provided code.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, code))
        {
            // Disable filled bars to produce a non‑filled barcode appearance.
            generator.Parameters.Barcode.FilledBars = false;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(filePath, BarCodeImageFormat.Png);
        }
    }
}