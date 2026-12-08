// Title: DataMatrix Barcode with Individual Padding Settings
// Description: Demonstrates how to set left, top, right, and bottom padding values for a DataMatrix barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to control barcode layout through the Parameters.Barcode.Padding API. It shows typical use of BarcodeGenerator, EncodeTypes, and image export classes to produce a PNG image with custom padding, a common requirement when integrating barcodes into UI designs or printed forms.
// Prompt: Specify individual left, top, right, and bottom paddings to align a DataMatrix barcode within a layout.
// Tags: datamatrix, padding, barcode, generation, image, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple demonstration of creating a DataMatrix barcode with custom padding on each side.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a DataMatrix barcode, applies individual paddings, and saves it as a PNG file.
    /// </summary>
    static void Main()
    {
        // Define and create the output directory in the system's temporary folder.
        string outputDir = Path.Combine(Path.GetTempPath(), "DataMatrixPaddingDemo");
        Directory.CreateDirectory(outputDir);

        // Build the full path for the resulting PNG image.
        string outputPath = Path.Combine(outputDir, "DataMatrixPadding.png");

        // Initialize a BarcodeGenerator for DataMatrix with the desired text.
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "Sample123"))
        {
            // Apply individual padding values (in pixels) to each side of the barcode.
            generator.Parameters.Barcode.Padding.Left.Pixels = 5f;
            generator.Parameters.Barcode.Padding.Top.Pixels = 10f;
            generator.Parameters.Barcode.Padding.Right.Pixels = 15f;
            generator.Parameters.Barcode.Padding.Bottom.Pixels = 20f;

            // Optionally adjust the module (dot) size of the DataMatrix.
            generator.Parameters.Barcode.XDimension.Pixels = 3f;

            // Save the generated barcode image to the specified path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image has been saved.
        Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
    }
}