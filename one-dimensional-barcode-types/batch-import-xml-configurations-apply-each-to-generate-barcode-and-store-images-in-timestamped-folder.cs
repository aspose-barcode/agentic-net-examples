// Title: Batch generate barcodes from XML configurations
// Description: This example shows how to export barcode generator settings to XML files, import each configuration, generate corresponding barcode images, and save them in a timestamped directory.
// Category-Description: Aspose.BarCode examples for configuration export/import and batch image generation. It covers the BarcodeGenerator class, its Parameters property for fine‑tuning, ExportToXml/ImportFromXml methods, and saving images with BarCodeImageFormat. Developers use these APIs to automate barcode creation pipelines, migrate settings, or integrate barcode generation into CI/CD workflows.
// Prompt: Batch import XML configurations, apply each to generate a barcode, and store images in a timestamped folder.
// Tags: barcode, batch, xml, export, import, generation, png, aspose.barcode

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates batch creation of barcodes by exporting generator settings to XML,
/// re‑importing each configuration, and saving the resulting images in a timestamped folder.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Executes the export‑import‑generate workflow.
    /// </summary>
    static void Main()
    {
        // --------------------------------------------------------------------
        // 1. Create a temporary folder to hold the XML configuration files.
        // --------------------------------------------------------------------
        string configFolder = Path.Combine(Path.GetTempPath(), "BarcodeConfigs_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(configFolder);

        // --------------------------------------------------------------------
        // 2. Define sample barcode configurations (symbology, text, XML file name).
        // --------------------------------------------------------------------
        var samples = new List<(BaseEncodeType encode, string text, string fileName)>
        {
            (EncodeTypes.QR, "Sample QR", "qr.xml"),
            (EncodeTypes.Code128, "CODE128123", "code128.xml"),
            (EncodeTypes.Pdf417, "PDF417 Sample Text", "pdf417.xml")
        };

        // --------------------------------------------------------------------
        // 3. Export each configuration to an individual XML file.
        // --------------------------------------------------------------------
        foreach (var (encode, text, fileName) in samples)
        {
            using (var generator = new BarcodeGenerator(encode, text))
            {
                // Example of adjusting a generator parameter (pixel size of X‑dimension).
                generator.Parameters.Barcode.XDimension.Pixels = 3;

                string xmlPath = Path.Combine(configFolder, fileName);
                generator.ExportToXml(xmlPath);
            }
        }

        // --------------------------------------------------------------------
        // 4. Create a timestamped output folder for the generated barcode images.
        // --------------------------------------------------------------------
        string outputFolder = Path.Combine(
            Path.GetTempPath(),
            "Barcodes_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));
        Directory.CreateDirectory(outputFolder);

        // --------------------------------------------------------------------
        // 5. Retrieve all XML files that were created in step 3.
        // --------------------------------------------------------------------
        string[] xmlFiles = Directory.GetFiles(configFolder, "*.xml");

        // --------------------------------------------------------------------
        // 6. Process each XML configuration: import, generate barcode, and save as PNG.
        // --------------------------------------------------------------------
        for (int i = 0; i < xmlFiles.Length; i++)
        {
            string xmlPath = xmlFiles[i];
            try
            {
                using (var generator = BarcodeGenerator.ImportFromXml(xmlPath))
                {
                    // Build a unique image file name for the current barcode.
                    string imageFileName = $"barcode_{i + 1}.png";
                    string imagePath = Path.Combine(outputFolder, imageFileName);

                    // Save the generated barcode image in PNG format.
                    generator.Save(imagePath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Generated barcode saved to: {imagePath}");
                }
            }
            catch (Exception ex)
            {
                // Log any errors that occur while processing an individual XML file.
                Console.WriteLine($"Failed to process '{Path.GetFileName(xmlPath)}': {ex.Message}");
            }
        }

        // --------------------------------------------------------------------
        // 7. Indicate that the batch processing has finished.
        // --------------------------------------------------------------------
        Console.WriteLine("Batch processing completed.");
    }
}