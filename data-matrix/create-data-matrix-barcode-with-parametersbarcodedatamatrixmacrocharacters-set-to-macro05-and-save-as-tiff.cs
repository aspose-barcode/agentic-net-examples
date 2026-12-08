// Title: Generate Data Matrix barcode with Macro05 and save as TIFF
// Description: Demonstrates creating a Data Matrix barcode, configuring Macro05 macro character, and saving the image as a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use BarcodeGenerator with EncodeTypes.DataMatrix. It covers setting barcode parameters such as XDimension and MacroCharacters, and saving the result in a specific image format. Developers working with 2D barcodes often need to customize macro characters for linking multiple symbols and export them to common image types like TIFF.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.MacroCharacters set to Macro05, and save as TIFF.
// Tags: datamatrix, macrocharacter, tiff, barcode-generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with Macro05 and saves it as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Determine and create the output directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "output");
        Directory.CreateDirectory(outputDir);

        // Build the full file path for the resulting TIFF image.
        string filePath = Path.Combine(outputDir, "DataMatrixMacro.tiff");

        // Initialize the barcode generator for Data Matrix with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ASPOSE"))
        {
            // Set the X dimension (module size) in pixels.
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure the macro character to Macro05.
            generator.Parameters.Barcode.DataMatrix.MacroCharacters = MacroCharacter.Macro05;

            // Save the generated barcode as a TIFF file.
            generator.Save(filePath, BarCodeImageFormat.Tiff);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to {filePath}");
    }
}