// Title: Barcode Generation with Retry Queue and Configurable Delay
// Description: Demonstrates how to generate barcodes using Aspose.BarCode with a retry mechanism that reprocesses failed tasks after a configurable delay.
// Category-Description: This example belongs to the Aspose.BarCode generation category, showcasing the use of BarcodeGenerator, EncodeTypes, and BarCodeImageFormat. It illustrates typical scenarios where developers need reliable barcode creation with automatic retries, useful in batch processing or unstable environments. The pattern is common for handling transient errors during image generation.
// Prompt: Implement a retry queue that reprocesses failed barcode generation tasks after a configurable delay.
// Tags: barcode, symbology, generation, retry, delay, aspose.barcode, async, png

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Aspose.BarCode;
using Aspose.BarCode.Generation;

/// <summary>
/// Represents a single barcode generation task with symbology, data, and output location.
/// </summary>
class BarcodeTask
{
    public string SymbologyName { get; }
    public string CodeText { get; }
    public string OutputPath { get; }

    public BarcodeTask(string symbologyName, string codeText, string outputPath)
    {
        SymbologyName = symbologyName;
        CodeText = codeText;
        OutputPath = outputPath;
    }
}

class Program
{
    /// <summary>
    /// Entry point for the barcode retry demo application.
    /// </summary>
    /// <param name="args">Command‑line arguments; optionally the delay in milliseconds.</param>
    static async Task Main(string[] args)
    {
        // ---------- Configurable parameters ----------
        int maxAttempts = 3;                     // Maximum number of retry attempts per task
        int delayMilliseconds = 1000;            // Default delay between retries (1 second)

        // Allow overriding the delay via the first command‑line argument
        if (args.Length > 0 && int.TryParse(args[0], out int parsedDelay) && parsedDelay > 0)
            delayMilliseconds = parsedDelay;

        // ---------- Prepare temporary output folder ----------
        string outputDir = Path.Combine(Path.GetTempPath(), "BarcodeRetryDemo_" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(outputDir);

        // ---------- Define sample barcode generation tasks ----------
        var tasks = new List<BarcodeTask>
        {
            new BarcodeTask("Code128", "Sample123", Path.Combine(outputDir, "code128.png")),
            new BarcodeTask("QR", "https://example.com", Path.Combine(outputDir, "qr.png")),
            new BarcodeTask("DataMatrix", "DataMatrixTest", Path.Combine(outputDir, "datamatrix.png"))
        };

        // ---------- Process each task with retry logic ----------
        foreach (var task in tasks)
        {
            await ProcessTaskAsync(task, maxAttempts, delayMilliseconds);
        }

        Console.WriteLine($"Processing completed. Barcodes saved to: {outputDir}");
    }

    /// <summary>
    /// Generates a barcode for the given task, retrying on failure up to the specified number of attempts.
    /// </summary>
    /// <param name="task">The barcode generation task.</param>
    /// <param name="maxAttempts">Maximum retry attempts.</param>
    /// <param name="delayMs">Delay in milliseconds between retries.</param>
    private static async Task ProcessTaskAsync(BarcodeTask task, int maxAttempts, int delayMs)
    {
        // Resolve the EncodeType based on the symbology name
        BaseEncodeType encodeType = ResolveEncodeType(task.SymbologyName);
        if (encodeType == null)
        {
            Console.WriteLine($"Unknown symbology: {task.SymbologyName}. Skipping task.");
            return;
        }

        // Attempt barcode generation with retry loop
        for (int attempt = 1; attempt <= maxAttempts; attempt++)
        {
            try
            {
                using (var generator = new BarcodeGenerator(encodeType, task.CodeText))
                {
                    // Example of a simple parameter adjustment
                    generator.Parameters.Barcode.XDimension.Pixels = 3f;
                    generator.Save(task.OutputPath, BarCodeImageFormat.Png);
                }

                Console.WriteLine($"Successfully generated '{task.SymbologyName}' barcode at attempt {attempt}.");
                break; // Success – exit retry loop
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Attempt {attempt} failed for '{task.SymbologyName}': {ex.Message}");
                if (attempt == maxAttempts)
                {
                    Console.WriteLine($"All attempts exhausted for '{task.SymbologyName}'. Task failed.");
                }
                else
                {
                    // Wait before the next retry
                    await Task.Delay(delayMs);
                }
            }
        }
    }

    /// <summary>
    /// Resolves a string symbology name to the corresponding <see cref="BaseEncodeType"/> using reflection.
    /// </summary>
    /// <param name="symbologyName">Name of the symbology (e.g., "Code128").</param>
    /// <returns>The matching <see cref="BaseEncodeType"/> or null if not found.</returns>
    private static BaseEncodeType ResolveEncodeType(string symbologyName)
    {
        // Try to find a public static field with the given name (case‑insensitive)
        var field = typeof(EncodeTypes).GetField(symbologyName, BindingFlags.Public | BindingFlags.Static | BindingFlags.IgnoreCase);
        if (field == null)
        {
            Console.WriteLine($"EncodeTypes does not contain a field named '{symbologyName}'.");
            return null;
        }

        return field.GetValue(null) as BaseEncodeType;
    }
}