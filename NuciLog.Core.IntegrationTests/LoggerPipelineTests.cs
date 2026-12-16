using System;

using NUnit.Framework;
using NuciLog.Core.IntegrationTests.Helpers;

namespace NuciLog.Core.IntegrationTests
{
    [TestFixture]
    public sealed class LoggerPipelineTests
    {
        [TestCase("Fatal", LogLevel.Fatal)]
        [TestCase("Error", LogLevel.Error)]
        [TestCase("Warn", LogLevel.Warn)]
        [TestCase("Info", LogLevel.Info)]
        [TestCase("Debug", LogLevel.Debug)]
        [TestCase("Verbose", LogLevel.Verbose)]
        public void GivenStructuredEntry_WhenLoggedAtALevel_ThenLevelAndRecordArePreserved(
            string levelName,
            LogLevel expectedLevel)
        {
            CapturingLogger logger = new();
            LogInfo detail = new(TestLogInfoKey.TestKey, "value");
            string message = $"{levelName} event";
            string expectedRecord =
                $"Operation＝StartUp͵OperationStatus＝SUCCESS͵Message＝{message}͵TestKey＝value";

            LogAtLevel(logger, expectedLevel, message, detail);

            Assert.That(logger.LastLogLevel, Is.EqualTo(expectedLevel));
            Assert.That(logger.LastLogLine, Is.EqualTo(expectedRecord));
            Assert.That(logger.WriteCount, Is.EqualTo(1));
        }

        [Test]
        public void GivenSensitiveFieldAndMultilineMessage_WhenLogged_ThenRecordIsSanitisedAndMasked()
        {
            CapturingLogger logger = new();
            LogInfo sensitiveDetail = new(TestLogInfoKey.SensitiveTestKey, "solar-token-613");

            logger.Info(Operation.StartUp, OperationStatus.InProgress, "line one\r\nline two", sensitiveDetail);

            Assert.That(
                logger.LastLogLine,
                Is.EqualTo(
                    "Operation＝StartUp͵OperationStatus＝INPROGRESS͵" +
                    "Message＝line one\\nline two͵SensitiveTestKey＝sola*****13"));
            Assert.That(sensitiveDetail.Value, Is.EqualTo("solar-token-613"));
        }

        [Test]
        public void GivenExceptionWithoutMessage_WhenLogged_ThenExceptionFieldsAreAppended()
        {
            CapturingLogger logger = new();
            logger.SetSourceContext<LoggerPipelineTests>();

            logger.Error(
                Operation.ShutDown,
                OperationStatus.Failure,
                new InvalidOperationException("failure\ndetail"));

            Assert.That(logger.SourceContext, Is.EqualTo(typeof(LoggerPipelineTests)));
            Assert.That(logger.LastLogLevel, Is.EqualTo(LogLevel.Error));
            Assert.That(
                logger.LastLogLine,
                Is.EqualTo(
                    "Operation＝ShutDown͵OperationStatus＝FAILURE͵" +
                    "Message＝An exception has occurred.͵" +
                    "Exception＝System.InvalidOperationException͵" +
                    "ExceptionMessage＝failure\\ndetail"));
        }

        [Test]
        public void GivenDuplicateFields_WhenLogged_ThenFirstPositionAndLastValueArePreserved()
        {
            CapturingLogger logger = new();
            LogInfo first = new(TestLogInfoKey.TestKey, "first");
            LogInfo other = new(TestLogInfoKey.TestKey2, "other");
            LogInfo last = new(TestLogInfoKey.TestKey, "last");

            logger.Info("event", first, other, last);

            Assert.That(
                logger.LastLogLine,
                Is.EqualTo("Message＝event͵TestKey＝last͵TestKey2＝other"));
        }

        [Test]
        public void GivenLevelFilteredSink_WhenLoggingAFilteredLevel_ThenFormatterIsNotInvoked()
        {
            CapturingLogger logger = new(LogLevel.Warn);

            logger.Info("suppressed event");

            Assert.That(logger.WriteCount, Is.Zero);
            Assert.That(logger.LastLogLine, Is.Empty);
        }

        [Test]
        public void GivenNullLogger_WhenLogging_ThenNoRecordIsProduced()
        {
            NullLogger logger = new();

            logger.Info("disabled event");

            Assert.That(logger.SourceContext, Is.Null);
        }

        private static void LogAtLevel(
            CapturingLogger logger,
            LogLevel level,
            string message,
            LogInfo detail)
        {
            switch (level)
            {
                case LogLevel.Fatal:
                    logger.Fatal(Operation.StartUp, OperationStatus.Success, message, detail);
                    break;
                case LogLevel.Error:
                    logger.Error(Operation.StartUp, OperationStatus.Success, message, detail);
                    break;
                case LogLevel.Warn:
                    logger.Warn(Operation.StartUp, OperationStatus.Success, message, detail);
                    break;
                case LogLevel.Info:
                    logger.Info(Operation.StartUp, OperationStatus.Success, message, detail);
                    break;
                case LogLevel.Debug:
                    logger.Debug(Operation.StartUp, OperationStatus.Success, message, detail);
                    break;
                default:
                    logger.Verbose(Operation.StartUp, OperationStatus.Success, message, detail);
                    break;
            }
        }
    }
}
