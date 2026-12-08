// Title: Generate Data Matrix Barcode with Automatic Sizing and Save as TIFF
// Description: This example creates a Data Matrix barcode using automatic version selection and ECC200 error correction, then saves it as a TIFF image.
// Category-Description: Demonstrates Aspose.BarCode barcode generation for Data Matrix symbology. It covers setting automatic version, selecting ECC200, and exporting to TIFF using BarcodeGenerator and related parameter classes. Useful for developers needing to create high‑density 2‑D barcodes for labeling, packaging, or inventory systems.
// Prompt: Generate a Data Matrix barcode with automatic size selection, ECC200, and save as TIFF.
// Tags: data matrix, barcode generation, automatic sizing, ecc200, tiff, aspose.barcode, barcodegenerator

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a Data Matrix barcode with automatic size selection,
/// applies ECC200 error correction, and saves the result as a TIFF image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output TIFF file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "datamatrix.tiff");

        // Ensure the output directory exists.
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a BarcodeGenerator for Data Matrix with the desired data.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Set the Data Matrix version to automatic selection.
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.Auto;

            // Use ECC200 error correction level.
            generator.Parameters.Barcode.DataMatrix.EccType = DataMatrixEccType.Ecc200;

            // Save the generated barcode as a TIFF image.
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
    }
}