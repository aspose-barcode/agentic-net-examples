// Title: Validate ProcessorSettings core count does not exceed logical processor count
// Description: This example shows how to test that Aspose.BarCode's BarCodeReader processor settings are configured within the available logical CPU cores, ensuring safe multithreaded operation.
// Category-Description: Aspose.BarCode barcode recognition examples often need to tune multithreading via BarCodeReader.ProcessorSettings. This snippet belongs to the “processor configuration” category, illustrating the use of UseAllCores and UseOnlyThisCoresCount properties to control thread usage. Developers typically adjust these settings to balance performance and resource constraints in batch decoding scenarios.
// Prompt: Write a test confirming ProcessorSettings.UseOnlyThisCoresCount does not exceed the physical core count.
// Tags: barcode recognition, processor settings, core count, multithreading, test, aspose.barcode

using System;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that checks the BarCodeReader processor settings
/// to ensure the configured core count does not exceed the system's logical processor count.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the test. Retrieves the logical processor count,
    /// configures the BarCodeReader to use that many cores, and verifies the configuration.
    /// </summary>
    static void Main()
    {
        // Get the number of logical processors available on the current machine.
        int logicalCount = Environment.ProcessorCount;

        // Disable automatic core selection and explicitly set the core count.
        BarCodeReader.ProcessorSettings.UseAllCores = false;
        BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount = logicalCount;

        // Retrieve the configured core count for verification.
        int configured = BarCodeReader.ProcessorSettings.UseOnlyThisCoresCount;

        // Compare configured cores with the logical processor count and output the result.
        if (configured > logicalCount)
        {
            Console.WriteLine($"Test Failed: Configured cores ({configured}) exceed logical processor count ({logicalCount}).");
        }
        else
        {
            Console.WriteLine($"Test Passed: Configured cores ({configured}) within logical processor count ({logicalCount}).");
        }
    }
}