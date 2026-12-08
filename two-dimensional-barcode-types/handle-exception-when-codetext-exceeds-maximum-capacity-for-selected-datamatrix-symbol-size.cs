// Title: DataMatrix barcode generation with version fallback handling
// Description: Demonstrates generating a DataMatrix barcode and handling the exception when the provided CodeText exceeds the capacity of the selected symbol size.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, focusing on DataMatrix symbology. It shows how to configure barcode parameters such as symbol version, enable exception throwing for invalid CodeText, and implement try‑catch logic to gracefully handle capacity limits. Developers working with DataMatrix often need to select appropriate symbol sizes or fallback to larger versions when the data payload is too big.
// Prompt: Handle exception when CodeText exceeds maximum capacity for the selected DataMatrix symbol size.
// Tags: datamatrix, barcode, exception, generation, aspose.barcode, image, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating DataMatrix barcodes with specific symbol versions and handling capacity exceptions.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example.
    /// </summary>
    static void Main()
    {
        // Create a temporary output directory for generated images
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for small and large symbol versions
        string smallPath = Path.Combine(outputDir, "DataMatrix_Small.png");
        string largePath = Path.Combine(outputDir, "DataMatrix_Large.png");

        // Prepare a CodeText that exceeds the capacity of the smallest DataMatrix version
        string longCodeText = new string('A', 30);

        // Attempt to generate a barcode using the smallest 10x10 version
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, longCodeText))
            {
                // Enable exception throwing when CodeText does not fit the selected symbol
                generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;
                // Set the specific DataMatrix version (10x10)
                generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_10x10;
                // Save the generated barcode image
                generator.Save(smallPath, BarCodeImageFormat.Png);
                Console.WriteLine("Generated barcode with small version: " + smallPath);
            }
        }
        catch (Exception ex)
        {
            // Handle the case where the CodeText is too large for the 10x10 version
            Console.WriteLine("Failed with small version: " + ex.Message);
        }

        // Attempt to generate a barcode using a larger 32x32 version
        try
        {
            using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, longCodeText))
            {
                // Enable exception throwing for invalid CodeText
                generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = true;
                // Set a larger DataMatrix version (32x32) that can accommodate the CodeText
                generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_32x32;
                // Save the generated barcode image
                generator.Save(largePath, BarCodeImageFormat.Png);
                Console.WriteLine("Generated barcode with larger version: " + largePath);
            }
        }
        catch (Exception ex)
        {
            // Handle any unexpected errors during generation with the larger version
            Console.WriteLine("Failed with larger version: " + ex.Message);
        }
    }
}