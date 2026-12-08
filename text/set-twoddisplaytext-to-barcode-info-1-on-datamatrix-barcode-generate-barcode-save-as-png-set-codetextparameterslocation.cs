// Title: Set TwoDDisplayText and CodeText location on a DataMatrix barcode
// Description: Demonstrates how to assign a custom TwoDDisplayText to a DataMatrix barcode, position the code text below the symbol, and save the result as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.DataMatrix. It shows how to configure CodeTextParameters such as TwoDDisplayText and Location, which are common tasks when customizing barcode appearance for labeling and printing scenarios. Developers often need to adjust display text and its placement to meet branding or regulatory requirements.
// Prompt: Set TwoDDisplayText to "Barcode Info 1" on a DataMatrix barcode, generate barcode, save as PNG. Set CodeTextParameters.Location to CodeLocation.Below.
// Tags: datamatrix, setdisplaytext, setcodetextlocation, png, aspose.barcode, barcode generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates setting TwoDDisplayText and CodeText location on a DataMatrix barcode and saving it as PNG.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a DataMatrix barcode with custom display text, positions the code text below the symbol, and writes the image to the Output folder.
    /// </summary>
    static void Main()
    {
        // Define the output directory and ensure it exists
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Full path for the generated PNG file
        string outputPath = Path.Combine(outputDir, "DataMatrix_TwoDDisplayText.png");

        // Initialize the barcode generator for DataMatrix symbology
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix))
        {
            // Set the encoded data
            generator.CodeText = "Sample";

            // Set custom display text that appears with the barcode
            generator.Parameters.Barcode.CodeTextParameters.TwoDDisplayText = "Barcode Info 1";

            // Position the code text below the barcode symbol
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}