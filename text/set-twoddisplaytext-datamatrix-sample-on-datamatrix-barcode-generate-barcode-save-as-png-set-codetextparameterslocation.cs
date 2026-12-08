// Title: Generate DataMatrix barcode with custom display text and save as PNG
// Description: Demonstrates how to set a custom TwoDDisplayText on a DataMatrix barcode, position the human‑readable text below the symbol, and save the result as a PNG image using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It shows how to configure barcode parameters such as CodeTextParameters, TwoDDisplayText, and CodeLocation using the BarcodeGenerator class. Typical use cases include creating printable barcodes with readable text for inventory, shipping, or product labeling. Developers often need to customize the appearance and placement of human‑readable text when generating 2‑D symbols.
// Prompt: Set TwoDDisplayText "DataMatrix Sample" on a DataMatrix barcode, generate barcode, save as PNG. Set CodeTextParameters.Location to CodeLocation.Below.
// Tags: datamatrix, barcode, generation, png, aspose.barcode, displaytext, codetextparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a DataMatrix barcode with custom display text
/// and saves it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// Generates the barcode, configures text display options, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Build the full path for the output PNG file in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrixSample.png");

        // Create a BarcodeGenerator for a DataMatrix symbol with the initial code text "SampleCode".
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleCode"))
        {
            // Set the human‑readable text that appears with the barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "DataMatrix Sample";

            // Position the human‑readable text below the barcode symbol.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}