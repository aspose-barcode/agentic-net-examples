// Title: Create Data Matrix barcode with ECC200 and Macro05 and save as PNG
// Description: Demonstrates how to generate a Data Matrix barcode using Aspose.BarCode, configure ECC200 error correction and Macro05, and save the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, showing how to configure Data Matrix specific parameters such as error correction level and macro characters. It uses the BarcodeGenerator class together with EncodeTypes, DataMatrixEccType, and MacroCharacter enums to produce a customized barcode image. Developers often need to adjust these settings when creating high‑density Data Matrix codes for inventory, tracking, or packaging applications.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EccType set to ECC200, MacroCharacters set to Macro05, and save as PNG.
// Tags: data matrix, barcode generation, png, aspose.barcode, parameters

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides entry point for the Data Matrix barcode generation example.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a Data Matrix barcode with ECC200 error correction and Macro05, then saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_ECC200_Macro05.png");

        // Initialize the barcode generator for Data Matrix with sample data
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Optional: set X dimension to control the size of the barcode modules
            generator.Parameters.Barcode.XDimension.Pixels = 4;

            // Configure error correction level to ECC200
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Set macro character to Macro05
            generator.Parameters.Barcode.DataMatrix.MacroCharacters = MacroCharacter.Macro05;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}