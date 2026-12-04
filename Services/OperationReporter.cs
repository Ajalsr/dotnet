using System;
using static PipelineLab.Services.Operation;

namespace PipelineLab.Services;

public class OperationReporter
{
    private readonly ISingletonOp _singletonOp; 
    private readonly IScopedOp _scopedOp;

    private readonly ITransientOp _transientOp;

    public OperationReporter(ISingletonOp singletonOp, IScopedOp scopedOp, ITransientOp transientOp)
    {
        _scopedOp = scopedOp;
        _singletonOp = singletonOp;
        _transientOp = transientOp;
    }

    

    public OperationIds GetIds() => new OperationIds(_singletonOp.Id, _scopedOp.Id, _transientOp.Id);
}
