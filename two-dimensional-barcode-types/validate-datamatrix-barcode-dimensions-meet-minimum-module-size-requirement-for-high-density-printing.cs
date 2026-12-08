// Title: Validate DataMatrix XDimension against minimum module size for high‑density printing
// Description: Demonstrates checking the XDimension (module size) of a DataMatrix barcode, ensuring it meets the minimum point size required for high‑density printing, and adjusting it if necessary before saving the image.
// Category-Description: This example belongs to the barcode generation and parameter tuning category of Aspose.BarCode. It illustrates using BarcodeGenerator with EncodeTypes.DataMatrix, accessing the Parameters.Barcode.XDimension property, and handling common printing requirements such as minimum module size. Developers often need to validate and modify barcode dimensions to achieve optimal scan reliability and print quality, especially for high‑density outputs.
// Prompt: Validate DataMatrix barcode dimensions meet minimum module size requirement for high‑density printing.
// Tags: datamatrix, barcode, validation, xdimension, module size, high-density printing, generation, png, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates validation and adjustment of DataMatrix barcode module size for high‑density printing.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Checks XDimension against a minimum, adjusts if needed, and saves the barcode as PNG.
    /// </summary>
    static void Main()
    {
        // Minimum allowed module size in points for high‑density printing
        const float minModuleSizePoint = 0.5f;

        // Text to encode in the DataMatrix barcode
        string codeText = "ASPOSE";

        // Path for the generated PNG file (temporary folder)
        string outputPath = Path.Combine(Path.GetTempPath(), "DataMatrix.png");

        // Create a DataMatrix barcode generator with the specified text
        using (var generator = new BarcodeGenerator(EncodeTypes.DataMatrix, codeText))
        {
            // Intentionally set XDimension below the minimum to demonstrate validation
            generator.Parameters.Barcode.XDimension.Point = 0.4f;

            // Retrieve the current XDimension value
            float currentXDim = generator.Parameters.Barcode.XDimension.Point;

            // Validate the XDimension against the minimum requirement
            if (currentXDim < minModuleSizePoint)
            {
                Console.WriteLine($"XDimension {currentXDim}pt is below the minimum {minModuleSizePoint}pt for high‑density printing.");
                // Adjust XDimension to meet the minimum requirement
                generator.Parameters.Barcode.XDimension.Point = minModuleSizePoint;
                Console.WriteLine($"Adjusted XDimension to {minModuleSizePoint}pt.");
            }
            else
            {
                Console.WriteLine($"XDimension {currentXDim}pt meets the minimum requirement.");
            }

            // Save the barcode image as PNG
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine($"DataMatrix barcode saved to: {outputPath}");
        }
    }
}