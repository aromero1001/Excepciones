using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Text;

namespace Excepciones.Classs
{
    public class Result<T>
    {
        public T Value { get; }

        public bool IsSucess { get; }

        public string Error { get; }

        private Result(T value, bool isSucess, string error)
        {
            Value = value;
            IsSucess = isSucess;
            Error = error;
        }

        public static Result<T> Sucess(T value)
        {
            return new Result<T>(value, true, null);
        }

        public static Result<T> Failure(string error)
        {
            return new Result<T>(default, false, error);
        }
    }
}
