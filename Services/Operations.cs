using System;

namespace PipelineLab.Services;


    public interface ISingletonOp { Guid Id {get;}}

    public interface IScopedOp { Guid Id {get;}}

    public interface ITransientOp { Guid Id {get;}}

    public class Operation: ISingletonOp, IScopedOp, ITransientOp
    {
        public Guid Id {get; } = Guid.NewGuid();
    }

    public record OperationIds(Guid Singleton, Guid Scoped, Guid Transient);



