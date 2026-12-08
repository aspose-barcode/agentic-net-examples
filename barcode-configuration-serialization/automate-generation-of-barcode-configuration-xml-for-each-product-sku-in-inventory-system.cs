// Title: Generate barcode configuration XML and PNG images for product SKUs
// Description: Demonstrates how to create Code128 barcodes for a list of SKUs, export their configuration to XML, and save PNG images.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and export methods. Typical use cases include batch creation of barcode assets for inventory systems, where each product SKU requires a barcode definition and visual representation. Developers often need to automate XML configuration files and image outputs for downstream processing or integration.
// Prompt: Automate generation of barcode configuration XML for each product SKU in an inventory system.
// Tags: barcode, code128, xml export, image generation, aspose.barcode, inventory, sku

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;

/// <summary>
/// Demonstrates batch generation of Code128 barcodes, exporting configuration XML and PNG images for a set of product SKUs.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates barcode configurations and images for predefined SKUs.
    /// </summary>
    static void Main()
    {
        // Define a list of product SKUs to process.
        var skus = new List<string> { "SKU001", "SKU002", "SKU003", "SKU004", "SKU005" };

        // Determine a temporary output directory for the generated files.
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeConfigs");

        // Ensure the output directory exists.
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Iterate over each SKU and generate its barcode.
        foreach (var sku in skus)
        {
            // Initialize the barcode generator with Code128 symbology and the SKU as data.
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, sku))
            {
                // Set barcode visual parameters.
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black;
                generator.Parameters.BackColor = Aspose.Drawing.Color.White;

                // Export the barcode configuration to an XML file.
                string xmlPath = Path.Combine(outputDir, $"{sku}.xml");
                generator.ExportToXml(xmlPath);

                // Save the barcode as a PNG image.
                string imgPath = Path.Combine(outputDir, $"{sku}.png");
                generator.Save(imgPath, BarCodeImageFormat.Png);
            }
        }

        // Inform the user about the number of files generated and their location.
        Console.WriteLine($"Generated {skus.Count} barcode configuration XML files in: {outputDir}");
    }
}