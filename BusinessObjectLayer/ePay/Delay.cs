using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObjectLayer
{
    /// <summary>
    /// Represents a delay mechanism that implements the IDelay interface.
    /// </summary>
    public class Delay : IDelay
    {
        private readonly ILogger<Delay> logger; // Add logger
        
        public Delay(ILogger<Delay> logger) {
            this.logger = logger;
        }

        /// <summary>
        /// Asynchronously waits for a specified duration.
        /// </summary>
        /// <param name="millisecondsDelay">The amount of time, in milliseconds, to wait.</param>
        /// <returns>A task that completes after the specified delay.</returns>
        public async Task Wait(int millisecondsDelay)
        {
            logger.LogInformation("Delay for {millisecondsDelay}", millisecondsDelay);
            await Task.Delay(millisecondsDelay); // Introduces an asynchronous delay
        }

        /// <summary>
        /// Asynchronously waits for a specified duration.
        /// </summary>
        /// <param name="millisecondsDelay">The amount of time, in milliseconds, to wait.</param>
        /// <returns>A task that completes after the specified delay.</returns>
        public async Task Wait(int millisecondsDelay, CancellationToken cancellationToken)
        {
            logger.LogInformation("Delay for {millisecondsDelay}", millisecondsDelay);
            await Task.Delay(millisecondsDelay, cancellationToken); // Introduces an asynchronous delay
        }
    }
}
