// Title: MacroPdf417 Checksum Modification and XML Export/Import Example
// Description: Demonstrates how to generate a MacroPdf417 barcode, export its generator state to XML, modify the checksum, re-import the state, and save both original and modified barcodes.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on MacroPdf417 symbology. It showcases key API classes such as BarcodeGenerator, EncodeTypes, and BarCodeImageFormat, illustrating typical workflows like setting barcode parameters, exporting/importing generator state via XML, and rendering barcode images. Developers working with advanced PDF417 features often need to persist and modify generator configurations, making this pattern valuable for automation and batch processing scenarios.
/// Prompt: Modify MacroPdf417Checksum after import and re-export the generator state to a new XML file.
/// Tags: macropdf417, checksum, xml, export, import, barcode generation, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a MacroPdf417 barcode, exports its generator state to XML,
/// modifies the checksum, re-imports the state, and saves both original and modified barcodes.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Performs barcode generation, state export/import, and image saving.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // Prepare a temporary output directory for generated files
        // --------------------------------------------------------------------
        string outputDir = Path.Combine(Path.GetTempPath(), "MacroPdf417Demo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // Define file paths for XML representations and PNG images
        string xmlPath1 = Path.Combine(outputDir, "generatorOriginal.xml");
        string xmlPath2 = Path.Combine(outputDir, "generatorModified.xml");
        string imgPath1 = Path.Combine(outputDir, "BarcodeOriginal.png");
        string imgPath2 = Path.Combine(outputDir, "BarcodeModified.png");

        // --------------------------------------------------------------------
        // Create the initial barcode generator and configure MacroPdf417 settings
        // --------------------------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.MacroPdf417, "SampleMacroPdf417"))
        {
            // Set visual parameters
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            generator.Parameters.Barcode.Pdf417.Columns = 4;

            // Populate MacroPdf417 metadata
            generator.Parameters.Barcode.Pdf417.MacroPdf417FileID = 12345678;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentID = 12;
            generator.Parameters.Barcode.Pdf417.MacroPdf417SegmentsCount = 20;
            generator.Parameters.Barcode.Pdf417.MacroPdf417Checksum = 1234;

            // Export the generator's configuration to an XML file
            generator.ExportToXml(xmlPath1);

            // Render and save the original barcode image
            generator.Save(imgPath1, BarCodeImageFormat.Png);
        }

        // --------------------------------------------------------------------
        // Import the previously saved generator state, modify the checksum, and re-export
        // --------------------------------------------------------------------
        using (var importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath1))
        {
            // Update the MacroPdf417 checksum value
            importedGenerator.Parameters.Barcode.Pdf417.MacroPdf417Checksum = 5678;

            // Export the modified configuration to a new XML file
            importedGenerator.ExportToXml(xmlPath2);

            // Render and save the modified barcode image
            importedGenerator.Save(imgPath2, BarCodeImageFormat.Png);
        }

        // Output the locations of generated files for reference
        Console.WriteLine("Original XML: " + xmlPath1);
        Console.WriteLine("Modified XML: " + xmlPath2);
        Console.WriteLine("Original image: " + imgPath1);
        Console.WriteLine("Modified image: " + imgPath2);
    }
}