// Title: Asynchronous Mailmark 4-State Barcode Generation
// Description: Demonstrates generating a Mailmark 4‑State barcode asynchronously to avoid blocking the UI thread.
// Category-Description: This example belongs to the Aspose.BarCode complex barcode generation category. It showcases the use of Aspose.BarCode.ComplexBarcode classes such as ComplexBarcodeGenerator and MailmarkCodetext to create postal Mailmark symbols. Typical scenarios include high‑volume mail processing, batch barcode creation, and UI applications where long‑running barcode generation must not freeze the interface. Developers often need to run these operations on background threads and save the result in common image formats.
// Prompt: Implement asynchronous barcode generation with Task.Run to prevent UI thread blocking during complex Mailmark creation.
// Tags: mailmark, barcode, async, task.run, png, aspose.barcode, complexbarcode

using System;
using System.IO;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.ComplexBarcode;
using Aspose.BarCode.Generation;

/// <summary>
/// Demonstrates asynchronous generation of a Mailmark 4‑State barcode using Aspose.BarCode.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point. Sets up the output directory, runs barcode generation asynchronously, and reports the result.
    /// </summary>
    /// <param name="args">Command‑line arguments (not used).</param>
    static void Main(string[] args)
    {
        // Define a temporary output directory for the generated barcode image.
        string outputDir = Path.Combine(Path.GetTempPath(), "AsposeMailmarkDemo");
        if (!Directory.Exists(outputDir))
        {
            // Create the directory if it does not already exist.
            Directory.CreateDirectory(outputDir);
        }

        // Full path for the resulting PNG file.
        string outputPath = Path.Combine(outputDir, "Mailmark4State.png");

        // Run the barcode generation on a background thread to keep the UI responsive.
        Task generationTask = GenerateMailmarkAsync(outputPath);
        generationTask.Wait();

        // Inform the user where the file was saved.
        Console.WriteLine($"Mailmark 4-State barcode saved to: {outputPath}");
    }

    /// <summary>
    /// Generates a Mailmark 4‑State barcode and saves it to the specified path.
    /// The operation is executed inside <c>Task.Run</c> to offload work from the calling thread.
    /// </summary>
    /// <param name="outputPath">The file system path where the PNG image will be saved.</param>
    /// <returns>A <see cref="Task"/> representing the asynchronous operation.</returns>
    static Task GenerateMailmarkAsync(string outputPath)
    {
        return Task.Run(() =>
        {
            // Prepare the Mailmark codetext with required fields.
            var mailmarkCode = new MailmarkCodetext
            {
                Format = 4,
                VersionID = 1,
                Class = "0",
                SupplychainID = 384224,
                ItemID = 16563762,
                DestinationPostCodePlusDPS = "EF61AH8T "
            };

            // Create a generator for the complex Mailmark barcode.
            using (var generator = new ComplexBarcodeGenerator(mailmarkCode))
            {
                // Set the X‑dimension (module size) to 4 pixels for better readability.
                generator.Parameters.Barcode.XDimension.Pixels = 4;

                // Save the generated barcode as a PNG image.
                generator.Save(outputPath, BarCodeImageFormat.Png);
            }
        });
    }
}