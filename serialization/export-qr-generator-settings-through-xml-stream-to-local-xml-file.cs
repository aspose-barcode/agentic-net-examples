// Title: Export QR Barcode Generator Settings to XML File
// Description: Demonstrates how to export the configuration of a QR code generator to an XML stream and save it as a file, while also optionally creating a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class to configure QR code settings, export those settings via ExportToXml, and persist them. Typical use cases include persisting barcode configurations for later reuse, auditing, or sharing across systems. Developers working with barcode generation often need to serialize generator parameters and produce barcode images, making this pattern common in automated reporting and document processing workflows.
// Prompt: Export QR generator settings through an XML stream to a local XML file.
// Tags: qr, barcode, export, xml, settings, generation, aspose.barcode, png

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates exporting QR barcode generator settings to an XML file and saving a QR image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates a QR barcode generator, configures it, exports its settings to XML,
    /// and saves a PNG image of the barcode.
    /// </summary>
    static void Main()
    {
        // Prepare output directory and file paths
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);
        string xmlPath = Path.Combine(outputDir, "qrSettings.xml");
        string imagePath = Path.Combine(outputDir, "qr.png");

        // Create a QR barcode generator with sample text
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, "Sample QR Text"))
        {
            // Set QR-specific generation settings
            generator.Parameters.Barcode.XDimension.Pixels = 4f;
            generator.Parameters.Barcode.QR.ErrorLevel = QRErrorLevel.LevelM;

            // Export the generator state to an XML stream and save to a file
            using (var memoryStream = new MemoryStream())
            {
                generator.ExportToXml(memoryStream);
                memoryStream.Position = 0; // Reset stream position for reading

                using (var fileStream = new FileStream(xmlPath, FileMode.Create, FileAccess.Write))
                {
                    memoryStream.CopyTo(fileStream);
                }
            }

            // Optionally generate the QR barcode image and save as PNG
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Inform the user where the files have been saved
        Console.WriteLine($"QR generator settings exported to: {xmlPath}");
        Console.WriteLine($"QR barcode image saved to: {imagePath}");
    }
}