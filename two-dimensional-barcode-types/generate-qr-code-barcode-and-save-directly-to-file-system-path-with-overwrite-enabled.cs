// Title: Generate QR Code and Save as PNG with Overwrite
// Description: Demonstrates how to generate a QR Code barcode using Aspose.BarCode and save it directly to a file path, overwriting any existing file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with EncodeTypes.QR to create QR Code barcodes. It covers setting barcode parameters, ensuring output directories exist, and saving the barcode image in PNG format. Developers commonly use these APIs for creating machine‑readable codes for URLs, contact info, or product data, and need to manage file output reliably.
// Prompt: Generate a QR Code barcode and save directly to file system path with overwrite enabled.
// Tags: qr code, barcode generation, png output, overwrite, aspose.barcode, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an entry point that generates a QR Code barcode and saves it as a PNG file,
/// overwriting any existing file at the target location.
/// </summary>
class Program
{
    /// <summary>
    /// Generates a QR Code with sample text and writes it to a temporary PNG file.
    /// The file is created with overwrite enabled, ensuring the latest barcode is saved.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the system's temporary folder.
        // The file will be overwritten if it already exists.
        string outputPath = Path.Combine(Path.GetTempPath(), "qr_code.png");

        // Ensure the target directory exists before attempting to save the image.
        string directory = Path.GetDirectoryName(outputPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory);
        }

        // Create a BarcodeGenerator for QR Code symbology with sample text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Code Text"))
        {
            // Optional: adjust the module (pixel) size of the QR Code.
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the generated barcode as a PNG file.
            // The Save method overwrites the file if it already exists.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the QR Code image has been saved.
        Console.WriteLine($"QR Code saved to: {outputPath}");
    }
}