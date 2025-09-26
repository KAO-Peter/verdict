using JudgementUploader.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JudgementUploader.IRepository
{
    public interface IJudgementRepository
    {
        Task InsertBatchAsync(IEnumerable<Judgement> judgements, CancellationToken ct);

        Task BulkInsertAsync(IEnumerable<Judgement> judgements, CancellationToken ct);
    }
}
