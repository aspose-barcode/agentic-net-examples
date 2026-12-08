// Title: Encode AI 11 Production Date in GS1 Composite Barcode (YYMMDD)
// Description: Demonstrates how to embed the AI 11 production date in the 2‑dimensional component of a GS1 Composite barcode using the YYMMDD format and save it as a PNG image.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator with GS1CompositeBar symbology. It shows configuring X‑dimension, hiding linear text, selecting component types, and saving the barcode. Developers working with GS1 Composite barcodes often need to combine linear and 2‑D data, set GS1 AI values, and output images for labeling or verification.
// Prompt: Encode AI 11 (production date) in the 2D component of a GS1 Composite barcode using YYMMDD format.
// Tags: gs1 composite, barcode generation, png, aspose.barcode, encode types

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates a GS1 Composite barcode that includes AI 11 (production date) in the 2‑D component
/// and saves the result as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures its parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the temporary directory.
        string outputPath = Path.Combine(Path.GetTempPath(), "GS1CompositeAI11.png");

        // Linear component containing the GTIN (AI 01).
        string linearComponent = "(01)98898765432106";

        // 2‑D component containing the production date (AI 11) in YYMMDD format.
        string twoDComponent = "(11)991231";

        // Combine linear and 2‑D components using the '|' separator required for GS1 Composite.
        string codeText = $"{linearComponent}|{twoDComponent}";

        // Initialize the barcode generator with GS1 Composite symbology and the combined code text.
        using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.GS1CompositeBar, codeText))
        {
            // Set the X‑dimension (module width) to 2 pixels for better readability.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;

            // Hide the human‑readable text for the linear component.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;

            // Specify the type of the 2‑D component (CC‑A) and the linear component (GS1‑Code128).
            generator.Parameters.Barcode.GS1CompositeBar.TwoDComponentType = TwoDComponentType.CC_A;
            generator.Parameters.Barcode.GS1CompositeBar.LinearComponentType = EncodeTypes.GS1Code128;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"GS1 Composite barcode saved to: {outputPath}");
    }
}