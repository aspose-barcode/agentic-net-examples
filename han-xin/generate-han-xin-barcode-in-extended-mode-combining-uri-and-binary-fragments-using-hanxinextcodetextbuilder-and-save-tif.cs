// Title: Generate Han Xin Extended Mode Barcode with URI and Binary Fragments and Save as TIFF
// Description: This example demonstrates how to create a Han Xin barcode in Extended mode by combining a URI and binary data using HanXinExtCodetextBuilder, then saving the result as a TIFF image.
// Category-Description: Shows Aspose.BarCode barcode generation for Han Xin symbology, focusing on extended encoding with mixed data fragments. It uses BarcodeGenerator, HanXinExtCodetextBuilder, and related HanXin parameters to configure mode, error correction, and version. Developers needing to produce complex Han Xin barcodes for packaging, logistics, or data encoding can follow this pattern.
// Prompt: Generate a Han Xin barcode in Extended mode combining URI and Binary fragments using HanXinExtCodetextBuilder and save TIFF.
// Tags: hanxin, extended-mode, uri, binary, tiff, barcodegenerator, hanxincodetextbuilder

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Demonstrates generation of a Han Xin barcode in Extended mode with mixed URI and binary fragments,
/// and saves the resulting image as a TIFF file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Builds the extended codetext, configures the barcode generator,
    /// and writes the barcode image to disk.
    /// </summary>
    static void Main()
    {
        // Build extended codetext containing a URI fragment and a binary fragment
        var builder = new HanXinExtCodetextBuilder();
        builder.AddURI("https://example.com");   // Add a URI fragment
        builder.AddBinary("ABC123");             // Add a binary fragment
        string extendedCodeText = builder.GetExtendedCodetext();

        // Initialize the barcode generator for Han Xin symbology with the extended codetext
        using (var generator = new BarcodeGenerator(EncodeTypes.HanXin, extendedCodeText))
        {
            // Configure Han Xin specific parameters
            generator.Parameters.Barcode.HanXin.EncodeMode = HanXinEncodeMode.Extended; // Use Extended mode
            generator.Parameters.Barcode.HanXin.ErrorLevel = HanXinErrorLevel.L2;       // Optional error correction level
            generator.Parameters.Barcode.HanXin.Version = HanXinVersion.Auto;        // Automatic version selection

            // Optional visual styling
            generator.Parameters.Barcode.BarColor = Aspose.Drawing.Color.Black; // Barcode bars color
            generator.Parameters.BackColor = Aspose.Drawing.Color.White;       // Background color

            // Define output path and save the barcode as a TIFF image
            string outputPath = Path.Combine(Directory.GetCurrentDirectory(), "HanXinExtended.tif");
            generator.Save(outputPath, BarCodeImageFormat.Tiff);
            Console.WriteLine($"Han Xin barcode saved to {outputPath}");
        }
    }
}