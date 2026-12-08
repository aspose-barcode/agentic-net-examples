// Title: Generate Code128 barcode without human‑readable text
// Description: Demonstrates how to create a Code128 barcode, hide the human‑readable code text, and save the image to a file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to customize barcode appearance. Developers often need to produce barcodes that are machine‑readable only, omitting the textual representation for cleaner graphics or security reasons. The snippet shows typical steps: instantiate a generator, adjust visual parameters, and export the result.
// Prompt: Create a barcode, set ShowCodeText to false, and verify that no human‑readable text appears.
// Tags: code128, barcode, hide text, generation, png, aspose.barcode, codetextparameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Code128 barcode without displaying the human‑readable code text.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, hides the code text, saves the image, and writes verification info to the console.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define the output file path in the temporary folder.
        string outputPath = Path.Combine(Path.GetTempPath(), "barcode_no_text.png");

        // Create a BarcodeGenerator for Code128 with the desired value.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Hide the human‑readable text by setting its location to None.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);

            // Output the current CodeText location to verify the setting.
            Console.WriteLine("CodeText location set to: " + generator.Parameters.Barcode.CodeTextParameters.Location);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine("Barcode saved to: " + outputPath);
    }
}