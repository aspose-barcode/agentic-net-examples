// Title: Generate DataMatrix barcode with top caption
// Description: Demonstrates how to create a DataMatrix barcode, add a centered top caption with 10‑pixel padding, and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and caption parameters. Typical use cases include adding descriptive text above barcodes for labeling products, documents, or inventory items. Developers often need to control caption visibility, alignment, and padding while customizing barcode appearance.
// Prompt: Develop a script that generates DataMatrix barcodes with top caption padded 10 pixels and centered alignment.
// Tags: datamatrix, barcode, caption, padding, alignment, png, aspnet, aspose.barcodes

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a DataMatrix barcode with a top caption, custom padding, and centered alignment.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Creates output folder, configures the barcode, and saves the image.
    /// </summary>
    static void Main()
    {
        // Define a temporary directory to store the generated image
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixDemo");
        Directory.CreateDirectory(outputDir);

        // Full path for the output PNG file
        string outputPath = Path.Combine(outputDir, "DataMatrix_WithCaption.png");

        // Initialize the barcode generator for DataMatrix with the desired text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample123"))
        {
            // Optional: set the module (pixel) size of the barcode
            generator.Parameters.Barcode.XDimension.Pixels = 2;

            // Enable and configure the top caption
            generator.Parameters.CaptionAbove.Visible = true;
            generator.Parameters.CaptionAbove.Text = "Top Caption";
            generator.Parameters.CaptionAbove.Alignment = TextAlignment.Center;
            generator.Parameters.CaptionAbove.Padding.Top.Pixels = 10;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}