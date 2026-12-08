// Title: Generate DataMatrix barcode with custom display text and save as PNG
// Description: Creates a DataMatrix barcode from supplied payload, sets the displayed text below the barcode to "NewData", and saves the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use BarcodeGenerator with EncodeTypes.DataMatrix, configure CodeTextParameters (TwoDDisplayText and Location), and export the result in a common image format. Developers working with 2‑D barcodes often need to customize human‑readable text placement and image output for labeling, packaging, or inventory systems.
// Prompt: Generate a DataMatrix barcode from valid supplied payload data, set CodeTextParameters.TwoDDisplayText to "NewData", then save PNG. Use CodeLocation.Below for the displayed replacement text.
// Tags: datamatrix, barcode, generation, png, codetextparameters, aspose.barcode

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with custom two‑dimensional display text,
/// positioning the text below the symbol, and saving the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Accepts an optional payload argument, creates the barcode,
    /// applies display‑text settings, and writes the PNG file to disk.
    /// </summary>
    /// <param name="args">Command‑line arguments; the first argument is used as the barcode payload.</param>
    static void Main(string[] args)
    {
        // Determine the payload: use the first command‑line argument if provided, otherwise default to "SampleData".
        string payload = args.Length > 0 ? args[0] : "SampleData";
        if (string.IsNullOrEmpty(payload))
        {
            payload = "SampleData";
        }

        // Define the output file name.
        string outputPath = "DataMatrix.png";

        // Create a BarcodeGenerator for DataMatrix using the specified payload.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, payload))
        {
            // Set the human‑readable text that appears below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "NewData";

            // Position the display text below the barcode symbol.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Adjust the module size (pixel dimension) for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved.
        Console.WriteLine($"DataMatrix barcode saved to {outputPath}");
    }
}