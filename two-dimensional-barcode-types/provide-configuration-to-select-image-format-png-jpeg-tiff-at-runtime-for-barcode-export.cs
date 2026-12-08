// Title: Runtime selection of barcode image format (PNG, JPEG, TIFF)
// Description: Demonstrates how to choose an image format at runtime via command‑line arguments and generate a Code128 barcode using Aspose.BarCode.
// Category-Description: This example belongs to the Aspose.BarCode generation and export category, illustrating the use of BarcodeGenerator, BarCodeImageFormat, and EncodeTypes to create barcodes and save them as PNG, JPEG, or TIFF images. Developers often need to dynamically select output formats for integration with different systems or file‑type requirements.
// Prompt: Provide configuration to select image format (PNG, JPEG, TIFF) at runtime for barcode export.
// Tags: barcode symbology, generation, image format, png, jpeg, tiff, aspose.barcode, barcodegenerator, barcodelibrary

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates runtime selection of image format for barcode export using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Parses an optional command‑line argument to determine the output image format,
    /// generates a Code128 barcode, and saves it to a temporary folder.
    /// </summary>
    /// <param name="args">Command‑line arguments; first argument can be PNG, JPEG, or TIFF.</param>
    static void Main(string[] args)
    {
        // Determine desired image format (PNG, JPEG, TIFF) from command‑line arguments.
        string formatArg = args.Length > 0 ? args[0].Trim().ToUpperInvariant() : "PNG";
        BarCodeImageFormat imageFormat;
        string fileExtension;

        // Map the format argument to Aspose.BarCode image format and file extension.
        switch (formatArg)
        {
            case "PNG":
                imageFormat = BarCodeImageFormat.Png;
                fileExtension = "png";
                break;
            case "JPEG":
            case "JPG":
                imageFormat = BarCodeImageFormat.Jpeg;
                fileExtension = "jpg";
                break;
            case "TIFF":
                imageFormat = BarCodeImageFormat.Tiff;
                fileExtension = "tif";
                break;
            default:
                Console.WriteLine($"Unsupported format \"{formatArg}\". Falling back to PNG.");
                imageFormat = BarCodeImageFormat.Png;
                fileExtension = "png";
                break;
        }

        // Prepare output folder and file path.
        string outputFolder = Path.Combine(Path.GetTempPath(), "AsposeBarcodeDemo");
        if (!Directory.Exists(outputFolder))
        {
            Directory.CreateDirectory(outputFolder);
        }
        string outputPath = Path.Combine(outputFolder, $"barcode.{fileExtension}");

        // Generate a simple Code128 barcode and save it in the selected format.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "12345678"))
        {
            generator.Save(outputPath, imageFormat);
        }

        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}