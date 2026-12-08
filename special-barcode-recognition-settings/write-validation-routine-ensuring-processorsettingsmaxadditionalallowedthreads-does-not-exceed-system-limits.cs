// Title: Validate ProcessorSettings MaxAdditionalAllowedThreads against system thread pool limits
// Description: Demonstrates how to validate that Aspose.BarCode's ProcessorSettings.MaxAdditionalAllowedThreads does not exceed the maximum worker threads available in the .NET ThreadPool.
// Category-Description: This example belongs to the Aspose.BarCode configuration category, illustrating how to work with the BarCodeReader.ProcessorSettings class to control parallel processing. Developers often need to adjust the MaxAdditionalAllowedThreads property to optimize performance while staying within system thread pool constraints. The snippet shows retrieving ThreadPool limits, performing validation, and safely applying the setting.
// Prompt: Write a validation routine ensuring ProcessorSettings.MaxAdditionalAllowedThreads does not exceed system limits.
// Tags: barcode, configuration, threading, validation, aspose.barcode, processorsettings, maxadditionalallowedthreads

using System;
using System.Threading;
using Aspose.BarCode;
using Aspose.BarCode.BarCodeRecognition;

/// <summary>
/// Example program that validates and sets the MaxAdditionalAllowedThreads property
/// of Aspose.BarCode's ProcessorSettings without exceeding system thread pool limits.
/// </summary>
class Program
{
    /// <summary>
    /// Entry point of the example. Retrieves system thread limits, validates attempted values,
    /// and applies a safe setting to BarCodeReader.ProcessorSettings.
    /// </summary>
    static void Main()
    {
        // Retrieve the maximum number of worker threads that the .NET ThreadPool can use.
        ThreadPool.GetMaxThreads(out int maxWorkerThreads, out int _);
        Console.WriteLine($"System maximum worker threads: {maxWorkerThreads}");

        // ------------------------------------------------------------
        // Example 1: Attempt to set an invalid value that exceeds the limit.
        // ------------------------------------------------------------
        int attemptedValue = maxWorkerThreads + 5;
        try
        {
            // Validate the attempted value against the system maximum.
            ValidateMaxAdditionalAllowedThreads(attemptedValue, maxWorkerThreads);

            // If validation passes (it won't), assign the value to the processor settings.
            BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = attemptedValue;
            Console.WriteLine($"ProcessorSettings.MaxAdditionalAllowedThreads set to {attemptedValue}");
        }
        catch (ArgumentOutOfRangeException ex)
        {
            // Expected path: display the validation error.
            Console.WriteLine($"Validation error: {ex.Message}");
        }

        // ------------------------------------------------------------
        // Example 2: Set a valid value within system limits.
        // ------------------------------------------------------------
        int validValue = Math.Max(1, maxWorkerThreads / 2);
        // Validate the chosen value before applying it.
        ValidateMaxAdditionalAllowedThreads(validValue, maxWorkerThreads);
        BarCodeReader.ProcessorSettings.MaxAdditionalAllowedThreads = validValue;
        Console.WriteLine($"ProcessorSettings.MaxAdditionalAllowedThreads successfully set to {validValue}");
    }

    /// <summary>
    /// Validates that the requested MaxAdditionalAllowedThreads value is non‑negative
    /// and does not exceed the provided system maximum.
    /// </summary>
    /// <param name="value">The desired number of additional allowed threads.</param>
    /// <param name="systemMax">The maximum worker threads reported by the ThreadPool.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="value"/> is negative or greater than <paramref name="systemMax"/>.
    /// </exception>
    static void ValidateMaxAdditionalAllowedThreads(int value, int systemMax)
    {
        // Ensure the value is not negative.
        if (value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), "MaxAdditionalAllowedThreads cannot be negative.");
        }

        // Ensure the value does not exceed the system's maximum worker threads.
        if (value > systemMax)
        {
            throw new ArgumentOutOfRangeException(
                nameof(value),
                $"MaxAdditionalAllowedThreads ({value}) exceeds system maximum worker threads ({systemMax}).");
        }
    }
}