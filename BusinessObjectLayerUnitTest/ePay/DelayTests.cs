using BusinessObjectLayer;
using Microsoft.Extensions.Logging;
using Moq;
using NUnit.Framework;
using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Tasks;

namespace BusinessObjectLayer.Tests
{
    [ExcludeFromCodeCoverage]
    [TestFixture]
    public class DelayTests
    {
        private Mock<ILogger<Delay>> _mockLogger;
        private Delay _delay;

        [SetUp]
        public void Setup()
        {
            _mockLogger = new Mock<ILogger<Delay>>();
            _delay = new Delay(_mockLogger.Object);
        }

        // 1. Normal expected input
        [Test]
        public async Task Wait_WithValidDelay_CompletesSuccessfully()
        {
            var delayTime = 50;
            var cancellationToken = CancellationToken.None;

            var start = DateTime.UtcNow;
            await _delay.Wait(delayTime);
            var end = DateTime.UtcNow;

            Assert.That((end - start).TotalMilliseconds, Is.GreaterThanOrEqualTo(delayTime));
        }

        // 2. Edge case: zero delay
        [Test]
        public async Task Wait_WithZeroDelay_CompletesImmediately()
        {
            var delayTime = 0;
            var cancellationToken = CancellationToken.None;

            var start = DateTime.UtcNow;
            await _delay.Wait(delayTime, cancellationToken);
            var end = DateTime.UtcNow;

            Assert.That((end - start).TotalMilliseconds, Is.LessThan(10));
        }

        // 3. Edge case: cancellation
        [Test]
        public void Wait_WithCancelledToken_ThrowsTaskCanceledException()
        {
            var delayTime = 1000;
            using var cts = new CancellationTokenSource();
            cts.Cancel();

            Assert.That(async () => await _delay.Wait(delayTime, cts.Token),
                        Throws.TypeOf<TaskCanceledException>());
        }

        // 4. Invalid input: negative delay
        [Test]
        public void Wait_WithNegativeDelay_ThrowsArgumentOutOfRangeException()
        {
            var delayTime = -5;

            Assert.That(async () => await _delay.Wait(delayTime),
                        Throws.TypeOf<ArgumentOutOfRangeException>());
        }

        //// 5. Logging check for delay > 10ms
        //[Test]
        //public async Task Wait_WithDelayGreaterThan10ms_LogsInformation()
        //{
        //    var delayTime = 20;

        //    await _delay.Wait(delayTime);

        //    _mockLogger.Verify(
        //        x => x.Log(
        //            LogLevel.Information,
        //            It.IsAny<EventId>(),
        //            It.Is<It.IsAnyType>((v, t) => v.ToString().Contains("Delaying execution")),
        //            null,
        //            It.IsAny<Func<It.IsAnyType, Exception, string>>()),
        //        Times.Once);
        //}

        // 6. Logging check for delay <= 10ms
        //[Test]
        //public async Task Wait_WithDelayLessThanOrEqual10ms_DoesNotLog()
        //{
        //    var delayTime = 10;

        //    await _delay.Wait(delayTime);

        //    _mockLogger.Verify(
        //        x => x.Log(
        //            It.IsAny<LogLevel>(),
        //            It.IsAny<EventId>(),
        //            It.IsAny<It.IsAnyType>(),
        //            It.IsAny<Exception>(),
        //            It.IsAny<Func<It.IsAnyType, Exception, string>>()),
        //        Times.Never);
        //}
    }
}
