// Title: Batch generation of 100 Code128 barcodes with varying XDimension values saved as TIFF
// Description: Demonstrates how to create a series of Code128 barcodes where the XDimension (module width) changes for each image, and saves each barcode as a TIFF file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating batch processing, barcode parameter customization, and image export. It uses BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce multiple barcodes programmatically. Developers often need to generate large sets of barcodes with varying visual properties for testing, labeling, or printing workflows.
// Prompt: Implement batch processing to generate 100 barcodes with varying Millimeter XDimension values, storing each as TIFF.
// Tags: code128, xdimension, tiff, batch-processing, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch creation of 100 Code128 barcodes with incremental XDimension values and saves them as TIFF images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that generates the barcode series, writes them to a temporary folder, and logs progress to the console.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for the generated barcodes
        string outputFolder = Path.Combine(Path.GetTempPath(), "BatchBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputFolder);

        // Base XDimension in millimeters and the increment step for each barcode
        float startXDim = 0.5f;
        float stepXDim = 0.05f;

        // Generate 100 barcodes with increasing XDimension
        for (int i = 1; i <= 100; i++)
        {
            // Calculate XDimension for the current barcode
            float xDim = startXDim + (i - 1) * stepXDim;

            // Build the output file name (e.g., barcode_001.tiff)
            string fileName = $"barcode_{i:D3}.tiff";
            string filePath = Path.Combine(outputFolder, fileName);

            // Initialize the barcode generator with Code128 symbology and a unique value
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"Sample{i:D3}"))
            {
                // Apply the calculated XDimension (module width) in millimeters
                generator.Parameters.Barcode.XDimension.Millimeters = xDim;

                try
                {
                    // Save the barcode as a TIFF image
                    generator.Save(filePath, BarCodeImageFormat.Tiff);
                    Console.WriteLine($"Saved {fileName} with XDimension {xDim} mm");
                }
                catch (Exception ex)
                {
                    // Log any errors that occur during saving
                    Console.WriteLine($"Failed to save {fileName}: {ex.Message}");
                }
            }
        }

        // Inform the user where the generated files are located
        Console.WriteLine($"All barcodes generated in: {outputFolder}");
    }
}