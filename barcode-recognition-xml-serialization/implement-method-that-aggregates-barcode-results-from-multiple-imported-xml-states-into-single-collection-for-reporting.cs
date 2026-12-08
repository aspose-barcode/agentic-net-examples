// Title: Aggregate Barcode Results from Multiple XML States
// Description: Demonstrates how to import barcode reader states from XML files, associate them with images, and combine the recognition results into a single collection for reporting.
// Category-Description: This example belongs to the Aspose.BarCode state management category, illustrating the use of BarCodeReader.ImportFromXml, SetBarCodeImage, and ReadBarCodes to process previously saved reader configurations. Developers often need to persist barcode recognition settings, reuse them across sessions, and consolidate results from batch operations. The snippet shows typical workflow for generating barcodes, exporting reader state, and aggregating outcomes.
// Prompt: Implement a method that aggregates barcode results from multiple imported XML states into a single collection for reporting.
// Tags: barcode, aggregation, xml, import, result, aspose.barcode, code128, png, generation, recognition

using System;
using System.IO;
using System.Collections.Generic;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates aggregation of barcode recognition results from multiple imported XML states.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates sample barcodes, exports reader states, aggregates results, and displays them.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeAgg_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Prepare collections to hold paths of generated images and exported XML state files
        var imagePaths = new List<string>();
        var xmlPaths = new List<string>();

        // Generate sample barcode images and corresponding XML state files
        for (int i = 0; i < 3; i++)
        {
            string codeText = $"Sample{i + 1}";
            string imagePath = Path.Combine(tempFolder, $"barcode_{i}.png");
            string xmlPath = Path.Combine(tempFolder, $"state_{i}.xml");

            // Generate barcode image using Code128 symbology
            using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
            {
                generator.Save(imagePath, BarCodeImageFormat.Png);
            }

            // Create a BarCodeReader, configure a setting, and export its state to XML (image not included)
            using (var reader = new BarCodeReader())
            {
                // Example setting: strip FNC characters during recognition
                reader.BarcodeSettings.StripFNC = true;
                // Export the reader state to an XML file
                reader.ExportToXml(xmlPath);
            }

            // Store the generated file paths for later aggregation
            imagePaths.Add(imagePath);
            xmlPaths.Add(xmlPath);
        }

        // Aggregate results from the exported XML states and associated images
        List<BarCodeResult> aggregatedResults = AggregateResults(xmlPaths.ToArray(), imagePaths.ToArray());

        // Report aggregated results to the console
        Console.WriteLine("Aggregated Barcode Results:");
        foreach (var result in aggregatedResults)
        {
            Console.WriteLine($"Type: {result.CodeTypeName}, Text: {result.CodeText}");
        }

        // Cleanup temporary files (optional)
        try
        {
            Directory.Delete(tempFolder, true);
        }
        catch
        {
            // Ignore cleanup errors
        }
    }

    /// <summary>
    /// Imports barcode reader states from XML files, assigns corresponding images, reads barcodes, and aggregates the results.
    /// </summary>
    /// <param name="xmlPaths">Array of file paths to the exported XML state files.</param>
    /// <param name="imagePaths">Array of file paths to the barcode images that match the XML states.</param>
    /// <returns>List of <see cref="BarCodeResult"/> containing all recognized barcodes.</returns>
    static List<BarCodeResult> AggregateResults(string[] xmlPaths, string[] imagePaths)
    {
        var aggregated = new List<BarCodeResult>();

        // Ensure we process only the matching pairs of XML and image files
        int count = Math.Min(xmlPaths.Length, imagePaths.Length);
        for (int i = 0; i < count; i++)
        {
            try
            {
                // Import reader state from the XML file
                using (var reader = BarCodeReader.ImportFromXml(xmlPaths[i]))
                {
                    // Assign the corresponding barcode image to the imported reader
                    reader.SetBarCodeImage(imagePaths[i]);

                    // Perform barcode recognition
                    BarCodeResult[] results = reader.ReadBarCodes();

                    // Add any recognized results to the aggregated collection
                    if (results != null)
                    {
                        aggregated.AddRange(results);
                    }
                }
            }
            catch (ArgumentException ex)
            {
                // Handle cases where the image cannot be loaded (e.g., missing or corrupted file)
                Console.WriteLine($"Warning: Skipping file due to error - {ex.Message}");
            }
        }

        return aggregated;
    }
}