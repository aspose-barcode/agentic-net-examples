// Title: Asynchronous HIBC LIC Barcode Generation with Task.Run
// Description: Demonstrates generating a HIBC LIC barcode asynchronously using Aspose.BarCode's ComplexBarcodeGenerator to keep UI threads responsive.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category, showcasing how to create HIBC LIC (Health Industry Bar Code) secondary and additional data barcodes. It highlights key API classes such as ComplexBarcodeGenerator, HIBCLICSecondaryAndAdditionalDataCodetext, and SecondaryAndAdditionalData, which developers commonly use for pharmaceutical and medical device labeling scenarios. Ideal for developers needing non‑blocking barcode creation in desktop or web applications.
// Prompt: Implement asynchronous barcode generation for HIBC LIC using Task.Run to improve UI responsiveness.
// Tags: hibc, lic, barcode, asynchronous, task.run, aspose.barcode, complexbarcode

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;
using Aspose.BarCode.ComplexBarcode;

/// <summary>
/// Demonstrates asynchronous generation of a HIBC LIC barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point that creates the output folder, runs the async barcode generation, and reports the result.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static async Task Main(string[] args)
    {
        // Define and ensure the output directory exists
        string outputDir = Path.Combine(Path.GetTempPath(), "HIBC_LIC_Async");
        if (!Directory.Exists(outputDir))
        {
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the generated barcode image
        string outputPath = Path.Combine(outputDir, "HIBCLIC_Secondary.png");

        try
        {
            // Generate the barcode asynchronously
            await GenerateHibcLicBarcodeAsync(outputPath);
            Console.WriteLine($"Barcode generated at: {outputPath}");
        }
        catch (Exception ex)
        {
            // Report any errors that occur during generation
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    /// <summary>
    /// Generates a HIBC LIC barcode with secondary and additional data on a background thread.
    /// </summary>
    /// <param name="filePath">The file path where the barcode image will be saved.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    private static Task GenerateHibcLicBarcodeAsync(string filePath)
    {
        return Task.Run(() =>
        {
            // Prepare secondary and additional data for the barcode
            var secondaryData = new SecondaryAndAdditionalData
            {
                ExpiryDate = DateTime.Now.AddMonths(6),
                ExpiryDateFormat = HIBCLICDateFormat.MMDDYY,
                Quantity = 30,
                LotNumber = "LOT123",
                SerialNumber = "SERIAL123",
                DateOfManufacture = DateTime.Now.AddMonths(-1)
            };

            // Build the complex codetext that includes the secondary data
            var complexCodetext = new HIBCLICSecondaryAndAdditionalDataCodetext
            {
                BarcodeType = EncodeTypes.HIBCQRLIC,
                Data = secondaryData,
                LinkCharacter = '+'
            };

            // Generate the barcode and save it to the specified file
            using (var generator = new ComplexBarcodeGenerator(complexCodetext))
            {
                generator.Parameters.Barcode.XDimension.Pixels = 10f;
                generator.Save(filePath);
            }
        });
    }
}