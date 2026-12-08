// Title: Create and Decode a GS1 Composite Barcode with Separate 1D and 2D Parts
// Description: Demonstrates generating a GS1 Composite barcode using a ‘|’ delimiter to separate the linear (1D) and matrix (2D) code‑text parts, then reading the image to retrieve each component’s type and data.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category, showcasing the use of BarcodeGenerator for GS1 Composite symbology and BarCodeReader for decoding. Developers often need to create composite barcodes that combine linear and 2D data for supply‑chain applications, requiring configuration of component types and handling of GS1‑specific encoding rules.
// Prompt: Separate 1D and 2D CodeText parts with ‘|’ delimiter when creating a GS1 Composite barcode.
// Tags: gs1 composite, barcode generation, barcode recognition, csharp, aspose.barcode, 1d, 2d

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Demonstrates creating a GS1 Composite barcode with separate 1D and 2D code‑text parts,
/// saving it to a PNG file, and decoding it to display each component's details.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates the barcode, saves it, and reads it back.
    /// </summary>
    static void Main()
    {
        // Define the temporary output file path for the generated barcode image.
        string outputPath = Path.Combine(Path.GetTempPath(), "GS1Composite.png");

        // Prepare the composite code‑text: linear (1D) part and matrix (2D) part are separated by '|'.
        string codeText = "(01)98898765432106(3202)012345|(10)ABCD0123(240)0123456789";

        // Initialize the barcode generator for GS1 Composite symbology with the prepared code‑text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set basic visual parameters: module size and hide the human‑readable text.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the component types: linear part as GS1‑Code128 and 2D part as CC‑A (DataMatrix).
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;

            // Allow non‑GS1 data in the 2D component (optional, set to false to enforce strict GS1 encoding).
            generator.Parameters.Barcode.GS1CompositeBar.AllowOnlyGS1Encoding = false;

            // Save the generated barcode image to the defined path in PNG format.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");

        // Verify that the image file was created before attempting to read it.
        if (File.Exists(outputPath))
        {
            // Initialize a barcode reader configured for GS1 Composite decoding.
            using (BarCodeReader reader = new BarCodeReader(outputPath, DecodeType.GS1CompositeBar))
            {
                // Iterate through all decoded results (typically one for this example).
                foreach (BarCodeResult result in reader.ReadBarCodes())
                {
                    Console.WriteLine("=== Decoded GS1 Composite Barcode ===");
                    Console.WriteLine($"1D Component Type : {result.Extended.GS1CompositeBar.OneDType}");
                    Console.WriteLine($"1D Component Text : {result.Extended.GS1CompositeBar.OneDCodeText}");
                    Console.WriteLine($"2D Component Type : {result.Extended.GS1CompositeBar.TwoDType}");
                    Console.WriteLine($"2D Component Text : {result.Extended.GS1CompositeBar.TwoDCodeText}");
                }
            }
        }
        else
        {
            Console.WriteLine("Failed to locate the generated barcode image.");
        }
    }
}