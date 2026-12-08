// Title: Generate a Code39Extended barcode with custom settings and save as PNG
// Description: Demonstrates creating a Code39Extended (or fallback Code39FullASCII) barcode, disabling filled bars, setting a wide‑narrow ratio of 6, and saving the image as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category, illustrating how to configure barcode symbology options such as FilledBars and WideNarrowRatio. It uses the BarcodeGenerator class together with EncodeTypes to select the symbology, and BarCodeImageFormat for output. Developers often need to customize barcode appearance for printing or digital display, and this snippet shows a typical workflow for generating and saving barcodes in .NET applications.
// Prompt: Create a Code39Extended barcode, disable FilledBars, set WideNarrowRatio 6, write PNG.
// Tags: barcode, code39extended, filledbars, widenarrowratio, png, aspose.barcode, generation

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates generating a Code39Extended barcode with specific visual settings and saving it as a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Creates the barcode, configures parameters, and writes the image to disk.
    /// </summary>
    static void Main()
    {
        // Determine the full path for the output PNG file.
        string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "Code39Extended.png");

        // The text to encode in the barcode.
        string codeText = "ABC-123";

        // Resolve EncodeTypes.Code39Extended via reflection; if unavailable, fall back to Code39FullASCII.
        BaseEncodeType encodeType;
        FieldInfo field = typeof(EncodeTypes).GetField("Code39Extended");
        if (field != null)
        {
            encodeType = (BaseEncodeType)field.GetValue(null);
        }
        else
        {
            Console.WriteLine("EncodeTypes.Code39Extended not found; using EncodeTypes.Code39FullASCII instead.");
            encodeType = EncodeTypes.Code39FullASCII;
        }

        // Initialize the barcode generator with the selected symbology and text.
        using (BarcodeGenerator generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Disable filled bars for a lighter appearance.
            generator.Parameters.Barcode.FilledBars = false;

            // Set the wide-to-narrow bar ratio to 6 for increased bar width contrast.
            generator.Parameters.Barcode.WideNarrowRatio = 6;

            // Save the generated barcode as a PNG image.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Output the location of the saved barcode image.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}