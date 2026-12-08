// Title: Generate a rectangular DataMatrix barcode (10 rows x 30 columns) and save as PNG
// Description: This example creates a DataMatrix barcode using a rectangular shape approximating 10 rows and 30 columns, then saves it as a PNG image file.
// Category-Description: Demonstrates Aspose.BarCode generation of DataMatrix symbology with custom version settings. The example shows how to select a specific rectangular DataMatrix version, adjust module size, and export the barcode to a common image format. Developers working with inventory, tracking, or packaging often need to generate rectangular DataMatrix codes for space‑constrained labels.
// Prompt: Configure DataMatrix barcode to use rectangular shape with 10 rows and 30 columns.
// Tags: datamatrix, rectangular, barcode, generation, png, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate a rectangular DataMatrix barcode and save it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates output folder, configures the barcode generator,
    /// sets a rectangular DataMatrix version, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define a temporary output directory and ensure it exists
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixExample");
        Directory.CreateDirectory(outputDir);

        // Full path for the resulting PNG file
        string outputPath = Path.Combine(outputDir, "datamatrix.png");

        // Initialize the barcode generator for DataMatrix with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Choose a rectangular version that best matches 10 rows x 30 columns
            generator.Parameters.Barcode.DataMatrix.Version = DataMatrixVersion.ECC200_12x36;

            // Optionally adjust the size of each module (pixel) in points
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}