// Title: Generate Swiss Post Parcel Barcode and Save as PNG
// Description: Demonstrates how to create a Swiss Post Parcel barcode using Aspose.BarCode, configure visual parameters, and save the image to a local file.
// Category-Description: This example belongs to the Aspose.BarCode barcode generation category. It showcases the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat classes to produce barcodes for shipping and logistics scenarios. Developers commonly generate barcodes for parcel tracking, label printing, and integration with postal services; this snippet provides a concise reference for those typical tasks.
// Prompt: Set BarcodeGenerator.BarcodeType to EncodeTypes.SwissPostParcel, include parcel data, and save the barcode image locally.
// Tags: barcode generation, swisspostparcel, png, aspose.barcode, encode types, barcodeimageformat

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;

/// <summary>
/// Example program that creates a Swiss Post Parcel barcode and writes it to a PNG file.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the application. Generates the barcode and saves it locally.
    /// </summary>
    static void Main()
    {
        // Define the output file path in the current working directory.
        string outputPath = Path.Combine(Environment.CurrentDirectory, "SwissPostParcel.png");

        // Create a BarcodeGenerator for the Swiss Post Parcel symbology with the required parcel data.
        using (var generator = new BarcodeGenerator(EncodeTypes.SwissPostParcel, "98.34.123456.12345678"))
        {
            // Explicitly set the barcode type (redundant but clarifies intent).
            generator.BarcodeType = EncodeTypes.SwissPostParcel;

            // Optional: adjust visual appearance – module size and bar height.
            generator.Parameters.Barcode.XDimension.Pixels = 2f;
            generator.Parameters.Barcode.BarHeight.Pixels = 40f;

            // Save the generated barcode as a PNG image to the specified path.
            generator.Save(outputPath, BarCodeImageFormat.Png);
        }

        // Inform the user where the barcode image was saved.
        Console.WriteLine($"Barcode saved to: {outputPath}");
    }
}