// Title: Generate a Data Matrix barcode with EDIFACT encoding and 1-pixel X dimension
// Description: Demonstrates how to create a Data Matrix barcode using Aspose.BarCode, configure the EDIFACT encode mode, set a 1-pixel X dimension, and save the result as a JPEG image.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and DataMatrixEncodeMode to customize Data Matrix symbology. Typical use cases include generating compact machine‑readable codes for inventory, shipping, or tracking where specific encoding schemes and size constraints are required. Developers often need to adjust X dimension and encoding mode to meet industry standards or scanner compatibility.
// Prompt: Create a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to EDIFACT, set Parameters.Barcode.XDimension.Pixels to 1, and save as JPEG.
// Tags: data matrix, edifact, xdimension, jpeg, aspose.barcodes, barcode generation

using System;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating a Data Matrix barcode with EDIFACT encoding and saving it as JPEG.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file name
        string outputPath = "datamatrix_edifact.jpg";

        // Initialize the barcode generator for Data Matrix with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample"))
        {
            // Set the X dimension (module size) to 1 pixel
            generator.Parameters.Barcode.XDimension.Pixels = 1f;

            // Configure the Data Matrix encode mode to EDIFACT
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.EDIFACT;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"Barcode saved to {outputPath}");
    }
}