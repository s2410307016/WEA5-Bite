using BITE.Application.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Application.Results
{
    internal class LogicResult
    {
        public LogicStatus Status { get; init; }
        public string? ErrorMessage { get; init; }

        bool isSuccess => Status == LogicStatus.Success;

        public static LogicResult Success()
        {
            return new LogicResult
            {
                Status = LogicStatus.Success
            };
        }

        public static LogicResult NotFound(string? message = null)
        {
            return new LogicResult
            {
                Status = LogicStatus.NotFound,
                ErrorMessage = message
            };
        }

        public static LogicResult AlreadyExists(string? message = null)
        {
            return new LogicResult
            {
                Status = LogicStatus.AlreadyExists,
                ErrorMessage = message
            };
        }

        public static LogicResult InvalidInput(string? message = null)
        {
            return new LogicResult
            {
                Status = LogicStatus.InvalidInput,
                ErrorMessage = message
            };
        }

        public static LogicResult Forbidden(string? message = null)
        {
            return new LogicResult
            {
                Status = LogicStatus.Forbidden,
                ErrorMessage = message
            };
        }

        public static LogicResult Conflict(string? message = null)
        {
            return new LogicResult
            {
                Status = LogicStatus.Conflict,
                ErrorMessage = message
            };
        }
    }
}
