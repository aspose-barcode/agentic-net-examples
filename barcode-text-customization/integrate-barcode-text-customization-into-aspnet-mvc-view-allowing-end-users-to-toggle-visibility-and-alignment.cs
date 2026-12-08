// Title: Demonstrate barcode text visibility and alignment customization
// Description: Shows how to generate Code128 barcodes with hidden, left-aligned, and right-aligned text, useful for ASP.NET MVC scenarios where users control text display.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and CodeTextParameters to modify barcode text appearance. Developers often need to toggle text visibility or set alignment when embedding barcodes in web pages or reports. The snippet serves as a reference for common barcode rendering tasks in .NET applications.
// Prompt: Integrate barcode text customization into an ASP.NET MVC view, allowing end users to toggle visibility and alignment.
// Tags: code128, text-visibility, text-alignment, png, aspnet-mvc, aspose-barcodes, generation

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Generates sample barcodes demonstrating text visibility and alignment options.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates three barcode images:
    /// 1) hidden text,
    /// 2) left-aligned visible text,
    /// 3) right-aligned visible text.
    /// </summary>
    static void Main()
    {
        // In a real ASP.NET MVC app the images would be returned to a view.
        // This console example focuses on the core barcode text customization logic.

        // Prepare output directory.
        string outputDir = Path.Combine(Directory.GetCurrentDirectory(), "Output");
        Directory.CreateDirectory(outputDir);

        // Sample data to encode.
        string codeText = "Sample123";

        // 1. Generate barcode with hidden text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Hide the human‑readable text.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.None;
            string path = Path.Combine(outputDir, "Barcode_HiddenText.png");
            generator.Save(path, BarCodeImageFormat.Png);
            Console.WriteLine($"Saved barcode with hidden text to: {path}");
        }

        // 2. Generate barcode with left‑aligned visible text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Show text below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;
            // Align text to the left.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Left;
            string path = Path.Combine(outputDir, "Barcode_TextLeft.png");
            generator.Save(path, BarCodeImageFormat.Png);
            Console.WriteLine($"Saved barcode with left-aligned text to: {path}");
        }

        // 3. Generate barcode with right‑aligned visible text.
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, codeText))
        {
            generator.Parameters.Barcode.XDimension.Pixels = 2;
            // Show text below the barcode.
            generator.Parameters.Barcode.CodeTextParameters.Location = CodeLocation.Below;
            // Align text to the right.
            generator.Parameters.Barcode.CodeTextParameters.Alignment = TextAlignment.Right;
            string path = Path.Combine(outputDir, "Barcode_TextRight.png");
            generator.Save(path, BarCodeImageFormat.Png);
            Console.WriteLine($"Saved barcode with right-aligned text to: {path}");
        }
    }
}