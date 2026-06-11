using BITE.Application.Enums;
using BITE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace BITE.Application.Results
{
    public class LogicResultGeneric<T>
    {
        public LogicStatus Status { get; set; }
        public T? Value { get; set; }
        public string? ErrorMessage { get; set; }

        public bool IsSuccess => Status == LogicStatus.Success;

        public static LogicResultGeneric<T> Success(T value)
        {
            return new LogicResultGeneric<T>
            {
                Status = LogicStatus.Success,
                Value = value
            };
        }

        public static LogicResultGeneric<T> Success()
        {
            return new LogicResultGeneric<T>
            {
                Status = LogicStatus.Success
            };
        }

        public static LogicResultGeneric<T> NotFound(string? message = null)
        {
            return new LogicResultGeneric<T>
            {
                Status = LogicStatus.NotFound,
                ErrorMessage = message
            };
        }

        public static LogicResultGeneric<T> AlreadyExists(string? message = null)
        { 
            return new LogicResultGeneric<T>
            {
                Status = LogicStatus.AlreadyExists,
                ErrorMessage = message
            };
        }
        
        public static LogicResultGeneric<T> InvalidInput(string? message = null)
        {
            return new LogicResultGeneric<T>
            {
                Status = LogicStatus.InvalidInput,
                ErrorMessage = message
            };
        }
        
        public static LogicResultGeneric<T> Forbidden(string? message = null)
        {
            return new LogicResultGeneric<T>
            {
                Status = LogicStatus.Forbidden,
                ErrorMessage = message
            };
        }
        
        public static LogicResultGeneric<T> Conflict(string? message = null)
        {
            return new LogicResultGeneric<T>
            {
                Status = LogicStatus.Conflict,
                ErrorMessage = message
            };
        }
    }
}
