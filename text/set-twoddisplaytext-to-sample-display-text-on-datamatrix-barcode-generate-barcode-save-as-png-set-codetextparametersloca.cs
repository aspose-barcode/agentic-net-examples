// Title: Set DataMatrix TwoDDisplayText and CodeText location, save as PNG
// Description: Demonstrates how to set the TwoDDisplayText property and place the code text below a DataMatrix barcode, then generate and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to customize DataMatrix barcodes using the BarcodeGenerator class. It covers setting display text, adjusting code text location, and exporting the barcode to a PNG image—common tasks for developers creating printable or on‑screen barcodes with specific visual requirements.
// Prompt: Set TwoDDisplayText to "Sample Display Text" on a DataMatrix barcode, generate barcode, save as PNG. Set CodeTextParameters.Location to CodeLocation.Below.
// Tags: datamatrix, barcode, display text, code location, png, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a DataMatrix barcode with custom display text and code text positioning,
/// then saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its appearance,
    /// saves it to disk, and writes the output path to the console.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixSample.png");

        // Initialize the barcode generator for a DataMatrix symbology with the given code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "123456"))
        {
            // Set the human‑readable text that appears on the barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Sample Display Text";

            // Position the code text below the barcode graphic.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Render the barcode and save it as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}