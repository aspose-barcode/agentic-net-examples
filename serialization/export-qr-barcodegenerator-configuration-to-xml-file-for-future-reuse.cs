// Title: Export and Reuse QR Barcode Generator Configuration via XML
// Description: Demonstrates exporting a QR barcode generator's settings to an XML file and later importing them to generate identical barcodes.
// Category-Description: This example belongs to the Aspose.BarCode generation and configuration management category. It showcases the use of BarcodeGenerator, its Parameters, and the ExportToXml / ImportFromXml APIs to persist barcode settings. Typical scenarios include saving barcode templates for later reuse, sharing configurations across services, or version‑controlling barcode designs. Developers working with barcode creation, customization, and repeatable output will find these patterns essential.
// Prompt: Export a QR BarcodeGenerator configuration to an XML file for future reuse.
// Tags: qr, barcode, export, xml, configuration, aspose.barcode, generation, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides an example of exporting a QR barcode generator configuration to XML
/// and reusing it to create identical barcode images.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates a QR barcode, saves its configuration,
    /// generates an image, then reloads the configuration to produce a second image.
    /// </summary>
    static void Main()
    {
        // Prepare output directory
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Define file paths for XML configuration and PNG images
        string xmlPath = Path.Combine(outputDir, "qrConfig.xml");
        string imagePath = Path.Combine(outputDir, "qr.png");
        string loadedImagePath = Path.Combine(outputDir, "qr_loaded.png");

        // Create a QR barcode generator and configure its parameters
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Text"))
        {
            // Set module size (X dimension) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            // Choose error correction level
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Export the current configuration to an XML file for later reuse
            generator.ExportToXml(xmlPath);

            // Generate and save the barcode image using the current configuration
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Import the previously saved configuration from XML and generate another image
        using (BarcodeGenerator loadedGen = BarcodeGenerator.ImportFromXml(xmlPath))
        {
            loadedGen.Save(loadedImagePath, BarCodeImageFormat.Png);
        }

        // Inform the user where files have been saved
        Console.WriteLine("Configuration exported to: " + xmlPath);
        Console.WriteLine("Generated images saved to: " + outputDir);
    }
}