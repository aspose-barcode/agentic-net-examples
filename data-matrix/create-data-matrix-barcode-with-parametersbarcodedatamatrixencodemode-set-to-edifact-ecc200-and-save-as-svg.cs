// Title: Generate Data Matrix barcode with EDIFACT encoding and ECC200 error correction
// Description: Demonstrates creating a Data Matrix barcode using Aspose.BarCode, setting the encode mode to EDIFACT and ECC200, and saving the result as an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure Data Matrix specific parameters such as EncodeMode and EccType. Developers commonly use these APIs to produce high‑density 2‑D barcodes for inventory, tracking, and data exchange scenarios, and often need to export them to vector formats like SVG for web or print integration.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to EDIFACT, ECC200, and save as SVG.
// Tags: datamatrix, barcode, generation, svg, encode-mode, ecc200, aspnet, aspnetcore, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with EDIFACT encoding and ECC200 error correction, saved as SVG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode and writes it to a file.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output SVG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "DataMatrixEDIFACT_ECC200.svg");

        // Initialize the barcode generator for Data Matrix with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "ABC123"))
        {
            // Configure Data Matrix specific parameters: set encode mode to EDIFACT and error correction to ECC200.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.EDIFACT;
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            try
            {
                // Save the generated barcode as an SVG file.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Report any errors that occur during the save operation.
                Console.WriteLine($"Failed to save barcode as SVG: {ex.Message}");
            }
        }
    }
}