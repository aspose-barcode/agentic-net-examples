// Title: Create Data Matrix barcode with ECC200 and Auto encode mode saved as SVG
// Description: Demonstrates generating a Data Matrix barcode using Aspose.BarCode with ECC200 error correction and automatic encoding, then saving it as an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on Data Matrix symbology. It shows how to configure barcode parameters such as error correction level (EccType) and encoding mode (EncodeMode) using the BarcodeGenerator class. Developers commonly use these APIs to produce high‑density 2‑D barcodes for inventory, tracking, or packaging applications, and to export them in vector formats like SVG for web or print.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EccType set to ECC200, EncodeMode set to Auto, and save as SVG.
// Tags: datamatrix, ecc200, automode, svg, generation, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with ECC200 error correction and automatic encoding mode,
/// then saving the result as an SVG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode and writes it to the file system.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output SVG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix_ECC200_Auto.svg");

        // Initialize the barcode generator for Data Matrix symbology with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the error correction level to ECC200.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Configure the encoder to automatically select the optimal mode.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.Auto;

            try
            {
                // Save the generated barcode as an SVG image.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to {outputPath}");
            }
            catch (Exception ex)
            {
                // Output any errors that occur during the save operation.
                Console.WriteLine($"Error saving barcode: {ex.Message}");
            }
        }
    }
}