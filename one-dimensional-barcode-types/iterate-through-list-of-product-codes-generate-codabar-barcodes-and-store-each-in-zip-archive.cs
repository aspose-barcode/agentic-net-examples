// Title: Generate Codabar Barcodes and Package into ZIP
// Description: This example iterates a list of product codes, creates Codabar barcode images for each, and stores them in a single ZIP archive.
// Category-Description: Demonstrates Aspose.BarCode barcode generation using the BarcodeGenerator class with Codabar symbology. Typical scenarios include batch creation of product barcodes for inventory, packaging, or point‑of‑sale systems, where developers need to configure start/stop symbols, checksum modes, and output formats, then archive the results for distribution or storage. This example belongs to the “barcode generation and export” collection of Aspose.BarCode samples.
// Prompt: Iterate through a list of product codes, generate Codabar barcodes, and store each in a zip archive.
// Tags: codabar, barcode generation, zip archive, aspose.barcode, image output, png

using System;
using System.IO;
using System.IO.Compression;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates how to generate Codabar barcodes for a set of product codes
/// and package the resulting PNG images into a ZIP archive using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates barcodes, writes them to a ZIP file,
    /// and outputs the location of the created archive.
    /// </summary>
    static void Main()
    {
        // Define the list of product codes to be encoded as Codabar barcodes.
        string[] productCodes = new string[]
        {
            "A12345B",
            "C67890D",
            "B112233A",
            "D445566C",
            "A777888B"
        };

        // Determine the full path for the output ZIP archive in the current directory.
        string zipPath = Path.Combine(Directory.GetCurrentDirectory(), "CodabarBarcodes.zip");

        // Create a file stream for the ZIP archive and open a ZipArchive in create mode.
        using (FileStream zipFileStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write))
        {
            using (ZipArchive zipArchive = new ZipArchive(zipFileStream, ZipArchiveMode.Create, true))
            {
                // Iterate over each product code, generate a barcode, and add it to the ZIP.
                foreach (string code in productCodes)
                {
                    // Initialize the barcode generator with Codabar symbology and the current code.
                    using (BarcodeGenerator generator = new BarcodeGenerator(EncodeTypes.Codabar, code))
                    {
                        // Configure Codabar-specific parameters.
                        generator.Parameters.Barcode.Codabar.StartSymbol = CodabarSymbol.A;
                        generator.Parameters.Barcode.Codabar.StopSymbol = CodabarSymbol.A;
                        generator.Parameters.Barcode.Codabar.ChecksumMode = CodabarChecksumMode.Mod16;
                        generator.Parameters.Barcode.FilledBars = false;
                        generator.Parameters.Barcode.ThrowExceptionWhenCodeTextIncorrect = false;

                        // Save the generated barcode image to a memory stream in PNG format.
                        using (MemoryStream ms = new MemoryStream())
                        {
                            generator.Save(ms, BarCodeImageFormat.Png);
                            ms.Position = 0; // Reset stream position for reading.

                            // Create a new entry in the ZIP archive for this barcode image.
                            ZipArchiveEntry entry = zipArchive.CreateEntry($"{code}.png");
                            using (Stream entryStream = entry.Open())
                            {
                                // Copy the PNG data from the memory stream into the ZIP entry.
                                ms.CopyTo(entryStream);
                            }
                        }
                    }
                }
            }
        }

        // Inform the user where the ZIP archive has been saved.
        Console.WriteLine($"Generated zip archive at: {zipPath}");
    }
}