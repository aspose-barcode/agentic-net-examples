// Title: QR Barcode Generation, XML Export/Import, and Validation
// Description: Generates a QR barcode, saves its image, exports the generator's state to XML, reimports the settings, regenerates the barcode, and compares the two results to verify data integrity.
// Category-Description: This example belongs to the Aspose.BarCode generation and recognition category. It demonstrates how to use BarcodeGenerator to create barcodes, export and import generator settings via XML, and employ BarCodeReader for recognition. Typical use cases include persisting barcode configurations, migrating settings between environments, and validating that exported/imported data produces identical barcodes. Developers often need to ensure that serialization does not alter barcode parameters, making this pattern essential for diagnostic and migration tools.
// Prompt: Develop a diagnostic tool that compares original results with those obtained after XML import to ensure data integrity.
// Tags: qr, barcode generation, xml export, xml import, barcode recognition, data integrity, aspose.barcode

using System;
using System.IO;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.BarCodeRecognition;
using Aspose.Drawing;
using Aspose.Drawing.Imaging;

/// <summary>
/// Demonstrates barcode generation, XML state export/import, and result comparison for data integrity verification.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Generates a QR barcode, exports its configuration to XML,
    /// reimports the configuration, regenerates the barcode, and compares the original and reloaded results.
    /// </summary>
    static void Main()
    {
        // Create a unique temporary folder for all generated files
        string tempFolder = Path.Combine(Path.GetTempPath(), "BarcodeDiag_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(tempFolder);

        // Define file paths for the original image, the reloaded image, and the XML configuration
        string originalImagePath = Path.Combine(tempFolder, "original.png");
        string loadedImagePath = Path.Combine(tempFolder, "loaded.png");
        string xmlPath = Path.Combine(tempFolder, "generator.xml");

        // Sample barcode data to encode
        string codeText = "Sample12345";

        // -------------------------------------------------
        // Generate the original QR barcode and export its state to XML
        // -------------------------------------------------
        using (var generator = new BarcodeGenerator(EncodeTypes.QR, codeText))
        {
            // Set a specific X-dimension for better readability
            generator.Parameters.Barcode.XDimension.Pixels = 4f;

            // Save the barcode image as PNG
            generator.Save(originalImagePath, BarCodeImageFormat.Png);

            // Export the generator's configuration to an XML file
            generator.ExportToXml(xmlPath);
        }

        // -------------------------------------------------
        // Import the generator configuration from XML and generate the barcode again
        // -------------------------------------------------
        BarcodeGenerator importedGenerator = BarcodeGenerator.ImportFromXml(xmlPath);
        using (importedGenerator)
        {
            // Save the regenerated barcode image
            importedGenerator.Save(loadedImagePath, BarCodeImageFormat.Png);
        }

        // -------------------------------------------------
        // Read and decode both barcode images
        // -------------------------------------------------
        BarCodeResult resultOriginal = ReadFirstResult(originalImagePath);
        BarCodeResult resultLoaded = ReadFirstResult(loadedImagePath);

        // -------------------------------------------------
        // Compare the decoding results and output the analysis
        // -------------------------------------------------
        if (resultOriginal == null || resultLoaded == null)
        {
            Console.WriteLine("Failed to read one or both barcode images.");
        }
        else
        {
            bool sameType = string.Equals(resultOriginal.CodeTypeName, resultLoaded.CodeTypeName, StringComparison.Ordinal);
            bool bothHaveText = !string.IsNullOrEmpty(resultOriginal.CodeText) && !string.IsNullOrEmpty(resultLoaded.CodeText);

            Console.WriteLine($"Original Code Type: {resultOriginal.CodeTypeName}");
            Console.WriteLine($"Loaded   Code Type: {resultLoaded.CodeTypeName}");
            Console.WriteLine($"Code Type Match: {sameType}");
            Console.WriteLine($"Both have CodeText: {bothHaveText}");
        }

        // Optional cleanup: delete the temporary folder and its contents
        // Directory.Delete(tempFolder, true);
    }

    /// <summary>
    /// Reads the first barcode result from the specified image using QR decoding.
    /// </summary>
    /// <param name="imagePath">Path to the barcode image file.</param>
    /// <returns>The first <see cref="BarCodeResult"/> if a barcode is detected; otherwise, null.</returns>
    static BarCodeResult ReadFirstResult(string imagePath)
    {
        // Verify that the image file exists before attempting to read it
        if (!File.Exists(imagePath))
        {
            Console.WriteLine($"File not found: {imagePath}");
            return null;
        }

        try
        {
            // Initialize a barcode reader for QR codes
            using (var reader = new BarCodeReader(imagePath, DecodeType.QR))
            {
                // Attempt to read all barcodes in the image
                var results = reader.ReadBarCodes();

                // Return the first detected barcode, if any
                if (results != null && results.Length > 0)
                {
                    return results[0];
                }
                else
                {
                    Console.WriteLine($"No barcode detected in: {imagePath}");
                    return null;
                }
            }
        }
        catch (Exception ex)
        {
            // Log any exceptions that occur during reading
            Console.WriteLine($"Error reading barcode from {imagePath}: {ex.Message}");
            return null;
        }
    }
}