// Title: Batch generate barcodes from XML configurations
// Description: Demonstrates creating sample XML barcode configurations, importing them, generating PNG images, and logging any errors encountered during the process.
// Category-Description: This example belongs to the Aspose.BarCode batch processing category. It showcases the use of BarcodeGenerator for exporting configuration to XML, importing from XML, and saving barcode images. Typical scenarios include automated generation of multiple barcodes from predefined settings, error handling, and logging. Developers working with bulk barcode creation often need to manage configuration files, generate images in various formats, and capture processing issues for later review.
// Prompt: Batch process a directory of XML configuration files, generating corresponding barcode images and logging any errors encountered.
// Tags: barcode symbology, batch processing, xml import, png output, aspose.barcode, generation

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Provides a simple console application that creates sample XML barcode configurations,
/// imports them, generates PNG barcode images, and logs any processing errors.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Executes the batch creation, import, and image generation workflow.
    /// </summary>
    static void Main()
    {
        // Create a dedicated temporary folder for the batch operation
        string batchFolder = Path.Combine(Path.GetTempPath(), "BatchBarcodes_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(batchFolder);

        // Prepare sample XML configuration files
        List<string> xmlFiles = new List<string>();
        for (int i = 1; i <= 3; i++)
        {
            // Define the path for the current XML configuration file
            string xmlPath = Path.Combine(batchFolder, $"config{i}.xml");

            // Generate a barcode configuration and export it to XML
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, $"Sample{i}"))
            {
                generator.Parameters.Barcode.XDimension.Point = 2f;
                generator.ExportToXml(xmlPath);
            }

            // Keep track of the generated XML file paths
            xmlFiles.Add(xmlPath);
        }

        // Process each XML configuration: import, generate barcode image, log errors
        string logPath = Path.Combine(batchFolder, "process.log");
        foreach (string xmlFile in xmlFiles)
        {
            try
            {
                // Import barcode settings from the XML file
                using (var generator = BarcodeGenerator.ImportFromXml(xmlFile))
                {
                    // Determine the output image path (same name, .png extension)
                    string imagePath = Path.ChangeExtension(xmlFile, ".png");

                    // Save the generated barcode image in PNG format
                    generator.Save(imagePath, BarCodeImageFormat.Png);
                    Console.WriteLine($"Generated barcode image: {imagePath}");
                }
            }
            catch (Exception ex)
            {
                // Record any exception details to the log file
                string message = $"Error processing '{xmlFile}': {ex.Message}{Environment.NewLine}";
                File.AppendAllText(logPath, message);
                Console.WriteLine(message);
            }
        }

        // Inform the user that batch processing has finished
        Console.WriteLine($"Batch processing completed. Files are located in: {batchFolder}");
    }
}