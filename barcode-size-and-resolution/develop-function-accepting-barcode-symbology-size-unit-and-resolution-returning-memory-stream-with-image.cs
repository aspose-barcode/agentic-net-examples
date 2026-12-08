// Title: Generate Barcode Image and Return as MemoryStream
// Description: Demonstrates creating a barcode with a specified symbology, size unit, and resolution, then returning the image in a memory stream.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing how to use the BarcodeGenerator class together with EncodeTypes to produce barcodes. Typical use cases include creating dynamic barcode images for reports, labels, or web applications where developers need to control size units and image resolution. The snippet illustrates common steps such as resolving symbology via reflection, configuring XDimension, setting DPI, and saving to a MemoryStream in PNG format.
// Prompt: Develop function accepting barcode symbology, size unit, and resolution, returning memory stream with image.
// Tags: barcode, symbology, generation, png, memorystream, aspose.barcode, encode types, resolution, size unit

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Example program that generates a barcode image using Aspose.BarCode and writes it to a file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Generates a sample barcode and saves it to a temporary PNG file.
    /// </summary>
    static void Main()
    {
        // Sample arguments for demonstration
        string symbology = "Code128";
        string sizeUnit = "Pixels";
        float resolution = 300f;

        // Generate the barcode image as a memory stream
        using (MemoryStream barcodeStream = GenerateBarcode(symbology, sizeUnit, resolution))
        {
            // Define output path in the system's temporary folder
            string outputPath = Path.Combine(Path.GetTempPath(), "sample_barcode.png");

            // Write the memory stream contents to a file
            using (FileStream file = new FileStream(outputPath, FileMode.Create, FileAccess.Write))
            {
                barcodeStream.CopyTo(file);
            }

            Console.WriteLine($"Barcode image saved to: {outputPath}");
        }
    }

    /// <summary>
    /// Generates a barcode image based on the provided symbology, size unit, and resolution.
    /// </summary>
    /// <param name="symbologyName">Name of the barcode symbology (e.g., "Code128").</param>
    /// <param name="sizeUnit">Unit for XDimension (Pixels, Millimeters, Inches, or Point).</param>
    /// <param name="resolution">Image resolution in DPI.</param>
    /// <returns>A MemoryStream containing the barcode image in PNG format.</returns>
    static MemoryStream GenerateBarcode(string symbologyName, string sizeUnit, float resolution)
    {
        // Resolve symbology name to BaseEncodeType via reflection
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
            throw new ArgumentException($"Unknown symbology: {symbologyName}");

        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);

        // Create generator with sample code text
        var generator = new BarcodeGenerator(encodeType, "123456");

        // Set XDimension based on the requested unit
        switch (sizeUnit.Trim().ToLowerInvariant())
        {
            case "pixels":
                generator.Parameters.Barcode.XDimension.Pixels = 3f;
                break;
            case "millimeters":
                generator.Parameters.Barcode.XDimension.Millimeters = 1f;
                break;
            case "inches":
                generator.Parameters.Barcode.XDimension.Inches = 0.1f;
                break;
            case "point":
                generator.Parameters.Barcode.XDimension.Point = 12f;
                break;
            default:
                throw new ArgumentException($"Unsupported size unit: {sizeUnit}");
        }

        // Set image resolution (dots per inch)
        generator.Parameters.Resolution = resolution;

        // Save the barcode to a memory stream in PNG format
        MemoryStream ms = new MemoryStream();
        generator.Save(ms, BarCodeImageFormat.Png);
        ms.Position = 0; // Reset stream position for reading
        return ms;
    }
}