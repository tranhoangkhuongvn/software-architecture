namespace nShop.Core.Api.Abstractions.Models
{
    public class ResultError
    {
        public ResultError(ErrorCode code)
        {
            Code = code ?? throw new ArgumentNullException(nameof(code));
        }
        public ResultError(ErrorCode code, string message)
        {
            Code = code ?? throw new ArgumentNullException(nameof(code));
            Message = message ?? string.Empty;
        }

        public ErrorCode Code { get; set; }
        public string Message { get; set; } = string.Empty;

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            ResultError other = (ResultError)obj;
            return Code == other.Code && Message == other.Message;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Code, Message);
        }

        public static bool operator ==(ResultError error1, ResultError error2)
        {
            if (ReferenceEquals(error1, error2))
            {
                return true;
            }

            if (error1 is null || error2 is null)
            {
                return false;
            }

            return error1.Equals(error2);
        }

        public static bool operator !=(ResultError error1, ResultError error2)
        {
            return !(error1 == error2);
        }
    }

    public class ErrorCode
    {
        protected ErrorCode(string code)
        {
            Code = code ?? throw new ArgumentNullException(nameof(code));
        }

        public string Code { get; }

        public static ErrorCode Ok => new("Ok");
        public static ErrorCode NotFound => new("NotFound");
        public static ErrorCode BadParameter => new("BadParameter");
        public static ErrorCode InvalidReturnedData => new("InvalidReturnedData");
        public static ErrorCode ServiceError => new("ServiceError");
        public static ErrorCode Exception => new("Exception");

        public static implicit operator string(ErrorCode errorCode) => errorCode.Code;

        public override bool Equals(object? obj)
        {
            if (obj == null || GetType() != obj.GetType())
            {
                return false;
            }

            ErrorCode other = (ErrorCode)obj;
            return Code == other.Code;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Code);
        }

        public static bool operator ==(ErrorCode errorCode1, ErrorCode errorCode2)
        {
            if (ReferenceEquals(errorCode1, errorCode2))
            {
                return true;
            }

            if (errorCode1 is null || errorCode2 is null)
            {
                return false;
            }

            return errorCode1.Equals(errorCode2);
        }

        public static bool operator !=(ErrorCode errorCode1, ErrorCode errorCode2)
        {
            return !(errorCode1 == errorCode2);
        }
    }
}
