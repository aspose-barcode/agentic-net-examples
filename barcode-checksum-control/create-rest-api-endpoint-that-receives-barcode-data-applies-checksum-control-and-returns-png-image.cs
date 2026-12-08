// Title: Generate Barcode PNG with Optional Checksum
// Description: Demonstrates creating a barcode image using Aspose.BarCode, toggling checksum control based on input, and outputting the PNG as a Base64 string.
// Category-Description: This example belongs to the Aspose.BarCode generation category, illustrating how to use EncodeTypes, BarcodeGenerator, and related parameter classes to produce barcode images. Typical scenarios include generating barcodes for inventory, shipping, or point‑of‑sale systems where checksum validation may be required. Developers often need to select a symbology, set barcode text, enable or disable checksum, and export the result in common image formats such as PNG.
// Prompt: Create a REST API endpoint that receives barcode data, applies checksum control, and returns a PNG image.
// Tags: barcode, symbology, checksum, png, aspose.barcode, generation, console

using System;
using System.IO;
using System.Reflection;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Example program that generates a barcode image (PNG) with optional checksum control
/// and writes the image data as a Base64 string to the console.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Accepts optional command‑line arguments:
    /// 0 – symbology name (e.g., "Code128")
    /// 1 – barcode text
    /// 2 – checksum option ("yes" or "no")
    /// Generates the barcode and outputs the PNG as Base64.
    /// </summary>
    /// <param name="args">Command‑line arguments.</param>
    static void Main(string[] args)
    {
        // Default values for symbology, text, and checksum option
        string symbologyName = "Code128";
        string codeText = "12345678901231";
        string checksumOption = "yes";

        // Override defaults with supplied arguments, if any
        if (args.Length >= 1 && !string.IsNullOrWhiteSpace(args[0]))
            symbologyName = args[0];
        if (args.Length >= 2 && !string.IsNullOrWhiteSpace(args[1]))
            codeText = args[1];
        if (args.Length >= 3 && !string.IsNullOrWhiteSpace(args[2]))
            checksumOption = args[2];

        // Resolve the symbology name to a BaseEncodeType enum value using reflection
        FieldInfo field = typeof(EncodeTypes).GetField(symbologyName);
        if (field == null)
        {
            Console.WriteLine($"Unknown symbology: {symbologyName}");
            return;
        }

        BaseEncodeType encodeType = (BaseEncodeType)field.GetValue(null);
        bool enableChecksum = checksumOption.Equals("yes", StringComparison.OrdinalIgnoreCase);

        // Create the barcode generator with the selected type and text
        using (var generator = new BarcodeGenerator(encodeType, codeText))
        {
            // Configure checksum, colors, and background
            generator.Parameters.Barcode.IsChecksumEnabled = enableChecksum ? EnableChecksum.Yes : EnableChecksum.No;
            generator.Parameters.Barcode.BarColor = Color.Black;
            generator.Parameters.BackColor = Color.White;

            // Save the barcode to a memory stream in PNG format
            using (var ms = new MemoryStream())
            {
                generator.Save(ms, BarCodeImageFormat.Png);
                byte[] pngBytes = ms.ToArray();

                // Convert the PNG bytes to a Base64 string for easy transport
                string base64 = Convert.ToBase64String(pngBytes);
                Console.WriteLine(base64);
            }
        }
    }
}