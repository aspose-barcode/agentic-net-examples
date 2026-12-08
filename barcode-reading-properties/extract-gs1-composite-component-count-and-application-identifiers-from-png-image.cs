// Title: Extract GS1 Composite component count and AI from PNG image
// Description: Demonstrates how to read a GS1 Composite barcode from a PNG file, determine the number of components (linear and 2D) and extract the embedded Application Identifiers.
// Category-Description: This example belongs to the Aspose.BarCode barcode recognition category, illustrating the use of BarCodeReader with DecodeType.GS1CompositeBar. It shows how to access extended GS1 composite data, count linear and 2D components, and parse Application Identifiers using regular expressions. Developers working with GS1 Composite symbology can use this pattern to retrieve component information and AI values for inventory, logistics, and retail applications.
// Prompt: Extract GS1 Composite component count and application identifiers from a PNG image.
// Tags: gs1 composite, barcode recognition, png, application identifiers, component count, aspose.barcode, csharp

using System;
using System.IO;
using System.Text.RegularExpressions;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates extracting component count and Application Identifiers from a GS1 Composite barcode image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Reads a PNG image, decodes GS1 Composite barcode, and outputs component count and AIs.
    /// </summary>
    static void Main()
    {
        // Path to the PNG image containing a GS1 Composite barcode
        string imagePath = "gs1_composite.png";

        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return;
        }

        // Initialize the barcode reader for GS1 Composite decode type
        using (var reader = new BarCodeReader(imagePath, DecodeType.GS1CompositeBar))
        {
            BarCodeResult[] results = null;

            try
            {
                // Attempt to read all barcodes from the image
                results = reader.ReadBarCodes();
            }
            catch (Exception ex)
            {
                // Output any errors encountered during reading
                Console.WriteLine($"Error reading barcode: {ex.Message}");
                return;
            }

            // Check if any barcode results were returned
            if (results == null || results.Length == 0)
            {
                Console.WriteLine("No barcode detected.");
                return;
            }

            // Process each detected barcode result
            foreach (var result in results)
            {
                // Access the extended GS1 Composite data
                var ext = result.Extended.GS1CompositeBar;

                // Determine component count (linear and 2D parts)
                int componentCount = 0;
                if (!string.IsNullOrEmpty(ext.OneDCodeText))
                    componentCount++;
                if (!string.IsNullOrEmpty(ext.TwoDCodeText))
                    componentCount++;

                Console.WriteLine($"Component Count: {componentCount}");

                // Combine both code texts for AI extraction
                string combinedCodeText = $"{ext.OneDCodeText} {ext.TwoDCodeText}".Trim();

                // Extract Application Identifiers using regex pattern (e.g., (01), (10), etc.)
                var aiMatches = Regex.Matches(combinedCodeText, @"\(\d{2,4}\)");
                Console.WriteLine("Application Identifiers found:");
                foreach (Match match in aiMatches)
                {
                    Console.WriteLine($"  {match.Value}");
                }

                // Optionally, display the raw code texts for each component
                Console.WriteLine($"Linear Component CodeText: {ext.OneDCodeText}");
                Console.WriteLine($"2D Component CodeText: {ext.TwoDCodeText}");
            }
        }
    }
}