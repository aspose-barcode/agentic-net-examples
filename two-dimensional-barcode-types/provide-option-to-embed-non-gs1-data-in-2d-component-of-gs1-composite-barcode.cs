// Title: Generate GS1 Composite barcode with non‑GS1 data in the 2D component
// Description: Demonstrates how to create a GS1 Composite barcode where the linear component contains GS1 data and the 2D component holds arbitrary non‑GS1 text.
// Category-Description: This example belongs to the Aspose.BarCode generation category, focusing on GS1 Composite barcodes. It showcases the use of BarcodeGenerator, EncodeTypes, and GS1CompositeBar parameters to combine a GS1‑compliant linear component with a custom 2D component. Typical use cases include packaging labels that need both standardized product identifiers and additional information such as URLs or brand messages. Developers often need to control component types, encoding rules, and image output formats when working with composite symbologies.
// Prompt: Provide option to embed non‑GS1 data in the 2D component of a GS1 Composite barcode.
// Tags: gs1 composite, barcode generation, non-gs1 data, png output, aspose.barcode, c#

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a GS1 Composite barcode with a non‑GS1 2D component.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates the barcode using optional command‑line arguments for the linear and 2D components.
    /// </summary>
    /// <param name="args">First argument – linear component (GS1), second argument – 2D component (non‑GS1).</param>
    static void Main(string[] args)
    {
        // Linear component (must be valid GS1 data, e.g., GTIN‑14)
        string linearComponent = "(01)01234567890128";

        // 2D component (non‑GS1 data)
        string twoDComponent = "Aspose.BarCode";

        // Override defaults with command‑line arguments if provided
        if (args.Length >= 2)
        {
            linearComponent = args[0];
            twoDComponent = args[1];
        }

        // Combine components using the '|' separator required by GS1 Composite format
        string codeText = $"{linearComponent}|{twoDComponent}";

        // Determine output file path in the temporary folder
        string outputPath = Path.Combine(Path.GetTempPath(), "GS1Composite_NonGS1.png");

        // Create and configure the barcode generator
        using (var generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X‑dimension (module width) in pixels
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text (not needed for composite barcodes)
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify that the 2D component should be a CC‑C (DataMatrix) symbol
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_C;

            // Use GS1‑Code128 for the linear component
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Allow non‑GS1 data in the 2D component
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode as a PNG image
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}