namespace nShop.Core.Api.Abstractions.Models
{
    public class Result(IEnumerable<ResultError>? errors = default) 
    {
        public IEnumerable<ResultError> Errors { get; set; } = errors ?? [];
        public bool IsSuccess => !Errors.Any();
        public bool IsError => Errors.Any();

        public static Result Success()
        {
            return new Result();
        }
        public static Result Failure(IEnumerable<ResultError> errors)
        {
            return new Result(errors);
        }
        public static Result Failure(ResultError error)
        {
            return new Result([error]);
        }
        public static Result Failure(Exception exception)
        {
            return new Result([new ResultError(ErrorCode.Exception, exception.Message)]);
        }
    }


    public class Result<T>(T? data, IEnumerable<ResultError>? errors = default) where T : class
    {
        public T? Data { get; set; } = data;
        public IEnumerable<ResultError> Errors { get; set; } = errors ?? [];
        public bool IsSuccess => !Errors.Any();
        public bool IsError => Errors.Any();

        public static Result<T> Success(T data)
        {
            return new Result<T>(data);
        }
        public static Result<T> Failure(IEnumerable<ResultError> errors)
        {
            return new Result<T>(null, errors);
        }
        public static Result<T> Failure(ResultError error)
        {
            return new Result<T>(null, [error]);
        }
        public static Result<T> Failure(Exception exception)
        {
            return new Result<T>(null, [new ResultError(ErrorCode.Exception, exception.Message)]);
        }
    }
}
