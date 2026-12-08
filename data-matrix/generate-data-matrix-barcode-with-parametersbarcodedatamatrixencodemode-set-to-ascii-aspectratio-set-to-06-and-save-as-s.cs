// Title: Generate Data Matrix barcode as SVG with custom encoding and aspect ratio
// Description: Demonstrates creating a Data Matrix barcode, setting ASCII encoding mode and a 0.6 aspect ratio, then saving it as an SVG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to configure barcode parameters such as EncodeTypes, DataMatrixEncodeMode, and visual properties before rendering. Developers commonly use these APIs to produce machine‑readable symbols for inventory, tracking, or authentication, and often need to export them to vector formats like SVG for high‑quality printing or web display.
// Prompt: Generate a Data Matrix barcode with Parameters.Barcode.DataMatrix.EncodeMode set to ASCII, AspectRatio set to 0.6, and save as SVG.
// Tags: datamatrix, barcode, generation, svg, ascii, aspectratio, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that creates a Data Matrix barcode, configures encoding mode and aspect ratio,
/// and saves the result as an SVG file using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "DataMatrix.svg");

        // Initialize the barcode generator with Data Matrix symbology and sample data.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.DataMatrix, "SampleData"))
        {
            // Configure the Data Matrix specific parameters.
            // Set encoding mode to ASCII.
            generator.Parameters.Barcode.DataMatrix.EncodeMode = DataMatrixEncodeMode.ASCII;
            // Set the visual aspect ratio to 0.6.
            generator.Parameters.Barcode.DataMatrix.AspectRatio = 0.6f;

            try
            {
                // Save the generated barcode as an SVG image.
                generator.Save(outputPath, BarCodeImageFormat.Svg);
                Console.WriteLine($"Data Matrix barcode saved to: {outputPath}");
            }
            catch (Exception ex)
            {
                // Handle licensing limitation for SVG output.
                if (ex.Message != null && ex.Message.Contains("evaluation", StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Saving as SVG requires a full license. Barcode generated but not saved.");
                }
                else
                {
                    Console.WriteLine($"Error saving barcode: {ex.Message}");
                }
            }
        }
    }
}