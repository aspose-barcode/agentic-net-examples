// Title: Generate MSI barcode with UTF-8 encoding and save as JPEG
// Description: Demonstrates creating an MSI symbology barcode, encoding the data using UTF-8, and exporting the image as a JPEG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use the BarcodeGenerator class to produce barcodes. Typical use cases include creating product identifiers, inventory tags, or any MSI-coded data for printing or digital display. Developers often need to set encoding, dimensions, and output formats using the Parameters and Save methods.
// Prompt: Generate an MSI barcode using UTF-8 encoding and save as JPEG.
// Tags: msi barcode, generation, utf-8, jpeg, aspose.barcode, encoding, image export

using System;
using System.IO;
using System.Text;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates generating an MSI barcode with UTF-8 encoding and saving it as a JPEG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures dimensions, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine output file path in the current directory
        string outputPath = Path.Combine(Environment.CurrentDirectory, "msi_barcode.jpg");

        // Initialize the barcode generator for MSI symbology
        using (var generator = new BarcodeGenerator(EncodeTypes.MSI))
        {
            // Set the code text with UTF-8 encoding
            generator.SetCodeText("123456789", Encoding.UTF8);

            // Adjust the X-dimension (module width) to 2 points
            generator.Parameters.Barcode.XDimension.Point = 2f;

            // Save the generated barcode as a JPEG image
            generator.Save(outputPath, BarCodeImageFormat.Jpeg);
        }

        // Inform the user where the file was saved
        Console.WriteLine($"MSI barcode saved to {outputPath}");
    }
}