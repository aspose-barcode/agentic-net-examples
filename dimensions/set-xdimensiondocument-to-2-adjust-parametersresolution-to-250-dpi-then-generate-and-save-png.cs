// Title: Generate Code128 barcode with custom XDimension and resolution, save as PNG
// Description: Demonstrates how to set the XDimension.Document to 2 and adjust the image resolution to 250 dpi before generating a Code128 barcode and saving it as a PNG file.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating the use of BarcodeGenerator, EncodeTypes, and the Parameters property to customize barcode appearance. Typical use cases include creating high‑resolution barcodes for printing or digital media where precise module sizing (XDimension) and image DPI are required. Developers often need to tweak these settings to meet branding guidelines or scanner specifications.
// Prompt: Set XDimension.Document to 2, adjust Parameters.Resolution to 250 dpi, then generate and save PNG.
// Tags: barcode, xdimension, resolution, png, aspose.barcode, generation, code128

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that creates a Code128 barcode, customizes its XDimension and resolution,
/// and saves the result as a PNG image.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application.
    /// </summary>
    static void Main()
    {
        // Define the full path for the output PNG file.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "barcode.png");

        // Create a BarcodeGenerator for Code128 with sample text "123456".
        using (var generator = new BarcodeGenerator(EncodeTypes.Code128, "123456"))
        {
            // Attempt to set XDimension.Document to 2 using reflection (property may not exist in all versions).
            object xDimension = generator.Parameters.Barcode.XDimension;
            PropertyInfo docProp = xDimension.GetType().GetProperty("Document", BindingFlags.Public | BindingFlags.Instance);
            if (docProp != null && docProp.CanWrite)
            {
                // Property exists; assign the desired value (float).
                docProp.SetValue(xDimension, 2f);
                Console.WriteLine("XDimension.Document set to 2.");
            }
            else
            {
                // Property not available; continue without setting it.
                Console.WriteLine("XDimension.Document property not available; skipping this setting.");
            }

            // Set the image resolution to 250 dots per inch.
            generator.Parameters.Resolution = 250f;
            Console.WriteLine("Resolution set to 250 dpi.");

            // Save the generated barcode as a PNG file.
            generator.Save(outputPath, BarCodeImageFormat.Png);
            Console.WriteLine($"Barcode saved to: {outputPath}");
        }
    }
}