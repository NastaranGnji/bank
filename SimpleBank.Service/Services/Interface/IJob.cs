using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SimpleBank.Service.Services.Interface
{
    public interface IJob
    {
        string Key { get; }
        string CronExpression { get; }
        void Execute();
    }
    public class FinalizeTransferJob : IJob
    {
        private readonly ITransferService _transferService;

        public FinalizeTransferJob(ITransferService transferService)
        {
            _transferService = transferService;
        }

        public string Key => "FinalizePendingTransfers";

        public string CronExpression => "0 */6 * * *"; // هر 6 ساعت

        public  void Execute()
        {
             _transferService.FinalizePendingTransfers();
        }
    }

}
