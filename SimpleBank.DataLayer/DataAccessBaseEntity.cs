using System;

namespace SimpleBank.DataLayer
{
    public abstract class DataAccessBaseEntity : IDataAccessEntity
    {
        /// <summary>
        /// Table Id
        /// </summary>
        public long Id { get; set; } 
        /// <summary>
        /// تاریخ اخرین تغییرات
        /// </summary>
        public  DateTime ModifiedDate { get; set; } = DateTime.Now;
        /// <summary>
        /// حذف شده
        /// </summary>
        public bool IsDelete { get; set; }
    }


    /// <summary>
    /// this interface is a Mark for reflection 
    /// </summary>
    public interface IDataAccessEntity
    {

    }

}
