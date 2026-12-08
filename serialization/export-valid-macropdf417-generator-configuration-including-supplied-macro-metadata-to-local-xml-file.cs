// Title: Export MacroPdf417 Barcode Generator Configuration to XML
// Description: Demonstrates configuring a MacroPdf417 barcode with macro metadata, exporting the generator settings to an XML file, and optionally saving a barcode image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on MacroPdf417 symbology. It showcases the use of BarcodeGenerator, EncodeTypes, and the Parameters API to set macro-specific properties, export configurations via ExportToXml, and render images. Developers working with advanced PDF417 features, such as segmented file transmission, can reference this pattern for creating and persisting barcode settings.
// Prompt: Export a valid MacroPdf417 generator configuration, including supplied macro metadata, to a local XML file.
// Tags: macropdf417, barcode generation, export xml, aspose.barcode, csharp

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MacroPdf417 barcode generator, configures macro metadata,
/// exports the configuration to an XML file, and saves a sample barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode, exports configuration, and writes output paths to console.
    /// </summary>
    static void Main()
    {
        // Define output file paths for the XML configuration and the barcode image.
        string xmlPath = Path.Combine(Directory.GetCurrentDirectory(), "MacroPdf417Config.xml");
        string imagePath = Path.Combine(Directory.GetCurrentDirectory(), "MacroPdf417.png");

        // Initialize a MacroPdf417 barcode generator with sample text.
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleMacroPdf417"))
        {
            // Set basic barcode appearance parameters.
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Configure macro-specific metadata (file ID, segment information, etc.).
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 1;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 5;
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileName = "file01";
            generator.Parameters.Barcode.Pdf417.MacroPdf417Checksum = 1234;
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileSize = 400000;
            generator.Parameters.Barcode.Pdf417.MacroPdf417TimeStamp = new DateTime(2019, 11, 1);
            generator.Parameters.Barcode.Pdf417.MacroPdf417Addressee = "street";
            generator.Parameters.Barcode.Pdf417.MacroPdf417Sender = "aspose";

            // Export the complete generator configuration to an XML file.
            generator.ExportToXml(xmlPath);

            // Optionally render and save the barcode image as PNG.
            generator.Save(imagePath, BarCodeImageFormat.Png);
        }

        // Inform the user where the files have been saved.
        Console.WriteLine($"MacroPdf417 configuration exported to: {xmlPath}");
        Console.WriteLine($"Sample barcode image saved to: {imagePath}");
    }
}